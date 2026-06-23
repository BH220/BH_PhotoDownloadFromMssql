using ImageMagick;
using Microsoft.Data.SqlClient;
using System.Diagnostics;

namespace BH_PhotoDownloadFromMssql
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            InitLoad();
        }

        private void InitLoad()
        {
            txtAddress.Text = SettingHelper.Instance.IP;
            txtPort.Text = SettingHelper.Instance.Port;
            txtId.Text = SettingHelper.Instance.Id;
            txtPw.Text = SettingHelper.Instance.Pw;
            txtDb.Text = SettingHelper.Instance.DbName;
            txtTables.Text = SettingHelper.Instance.TableName;
            txtPath.Text = SettingHelper.Instance.Dic;
            cmbCompress.SelectedIndex = SettingHelper.Instance.CompressIndex;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            SettingHelper.Instance.Save(txtAddress.Text, txtPort.Text, txtId.Text, txtPw.Text, txtDb.Text, txtTables.Text, txtPath.Text, cmbCompress.SelectedIndex);
            _ = ExtractionAsync();
        }

        // txtLog 안전 출력
        private void AppendLog(string message, int current = 0, int total = 0)
        {
            string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss} / ({current} / {total})] {message}{Environment.NewLine}";

            if (txtLog.InvokeRequired)
                txtLog.Invoke(() => { txtLog.AppendText(line); });
            else
                txtLog.AppendText(line);
        }

        private readonly ImageOptimizer _optimizer = new ImageOptimizer
        {
            OptimalCompression = true   // 시간이 더 걸리지만 최대한 압축
        };

        private async Task ExtractionAsync()
        {
            string connStr = new SqlConnectionStringBuilder
            {
                DataSource = $"{txtAddress.Text},{txtPort.Text}",
                InitialCatalog = txtDb.Text,
                UserID = txtId.Text,
                Password = txtPw.Text,
                TrustServerCertificate = true,
                ConnectTimeout = 15
            }.ConnectionString;

            string table = txtTables.Text;
            string saveDir = Path.Combine(txtPath.Text, DateTime.Now.ToString("yyyyMMddHHmmss"));

            btnStart.Enabled = false;
            try
            {
                AppendLog("작업을 시작합니다.");

                await Task.Run(async () =>
                {
                    using var conn = new SqlConnection(connStr);
                    await conn.OpenAsync();
                    AppendLog("DB 연결 성공.");

                    // 컬럼 자동 탐지
                    string seqColumn = GetIdentityColumn(conn, table);
                    string imageColumn = GetImageColumn(conn, table);

                    if (string.IsNullOrEmpty(seqColumn))
                    {
                        AppendLog("IDENTITY(자동증가) 컬럼을 찾을 수 없습니다.");
                        return;
                    }
                    if (string.IsNullOrEmpty(imageColumn))
                    {
                        AppendLog("이미지(VARBINARY/IMAGE) 컬럼을 찾을 수 없습니다.");
                        return;
                    }
                    AppendLog($"컬럼 탐지 완료. 키: {seqColumn} / 이미지: {imageColumn}");

                    // 전체 건수 조회
                    int total = await GetTotalCountAsync(conn, table, imageColumn);
                    AppendLog($"대상 {total}건 확인.");

                    if (total == 0)
                    {
                        AppendLog("처리할 데이터가 없습니다.");
                        return;
                    }

                    Directory.CreateDirectory(saveDir);

                    string sql = $"SELECT [{seqColumn}], [{imageColumn}] FROM [{table}] WHERE [{imageColumn}] IS NOT NULL";
                    using var cmd = new SqlCommand(sql, conn);
                    using var reader = await cmd.ExecuteReaderAsync();

                    int current = 0;
                    int count = 0;
                    while (await reader.ReadAsync())
                    {
                        current++;
                        if (reader.IsDBNull(1))
                        {
                            AppendLog("이미지가 NULL이라 건너뜁니다.", current, total);
                            continue;
                        }

                        string seq = reader.GetValue(0)?.ToString() ?? Guid.NewGuid().ToString();
                        byte[] bytes = (byte[])reader.GetValue(1);

                        string ext = GetImageExtension(bytes);
                        string filePath = Path.Combine(saveDir, $"{seq}{ext}");

                        long originalSize = bytes.Length;

                        using (var image = new MagickImage(bytes))
                        {
                            uint w = image.Width;
                            uint h = image.Height;

                            // 긴 변 기준 1024 비례 축소 (1024 이하는 유지)
                            if (w > 1024 || h > 1024)
                            {
                                var geo = new MagickGeometry(1024, 1024)
                                {
                                    IgnoreAspectRatio = false   // 비율 유지, 긴 변을 1024에 맞춤
                                };
                                image.Resize(geo);
                            }

                            if (ext == ".jpg")
                            {
                                image.Quality = 70;
                                image.Format = MagickFormat.Jpeg;
                            }

                            await image.WriteAsync(filePath);
                        }

                        var fi = new FileInfo(filePath);
                        if (_optimizer.IsSupported(fi))
                        {
                            _optimizer.LosslessCompress(fi);
                            fi.Refresh();
                        }

                        AppendLog($"저장: {seq}{ext} {originalSize:N0} -> {fi.Length:N0} bytes", current, total);
                        count++;
                    }

                    AppendLog($"완료. 총 {count}건 저장. 경로: {saveDir}", total, total);
                });
            }
            catch (Exception ex)
            {
                AppendLog($"오류: {ex.Message}");
            }
            finally
            {
                btnStart.Enabled = true;
            }
        }

        // 전체 건수 조회 (이미지 NOT NULL 기준)
        private async Task<int> GetTotalCountAsync(SqlConnection conn, string tableName, string imageColumn)
        {
            string sql = $"SELECT COUNT(*) FROM [{tableName}] WHERE [{imageColumn}] IS NOT NULL";
            using var cmd = new SqlCommand(sql, conn);
            object result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        // IDENTITY(자동증가) 단일 키 컬럼 탐지
        private string GetIdentityColumn(SqlConnection conn, string tableName)
        {
            const string sql = @"
                SELECT TOP 1 c.name
                FROM sys.columns c
                WHERE c.object_id = OBJECT_ID(@table) AND c.is_identity = 1
                ORDER BY c.column_id";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@table", tableName);
            return cmd.ExecuteScalar()?.ToString();
        }

        // 이미지(varbinary / image / binary) 컬럼 탐지 (1개 가정)
        private string GetImageColumn(SqlConnection conn, string tableName)
        {
            const string sql = @"
                SELECT TOP 1 c.name
                FROM sys.columns c
                JOIN sys.types t ON c.user_type_id = t.user_type_id
                WHERE c.object_id = OBJECT_ID(@table)
                  AND t.name IN ('varbinary', 'image', 'binary')
                ORDER BY c.column_id";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@table", tableName);
            return cmd.ExecuteScalar()?.ToString();
        }

        // 바이트 헤더로 확장자 판별
        private string GetImageExtension(byte[] bytes)
        {
            if (bytes.Length >= 3 && bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF) return ".jpg";
            if (bytes.Length >= 8 && bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47) return ".png";
            if (bytes.Length >= 6 && bytes[0] == 0x47 && bytes[1] == 0x49 && bytes[2] == 0x46) return ".gif";
            if (bytes.Length >= 2 && bytes[0] == 0x42 && bytes[1] == 0x4D) return ".bmp";
            return ".bin";
        }


        private void btnSelect_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog frm = new FolderBrowserDialog())
            {
                if(frm.ShowDialog() == DialogResult.OK)
                {
                    txtPath.Text = frm.SelectedPath;
                }
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            Process.Start("explorer.exe", txtPath.Text);
        }
    }
}
