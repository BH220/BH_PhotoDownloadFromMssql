using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace BH_PhotoDownloadFromMssql
{
    public class SettingHelper
    {
        private SettingModel settingModel { get; set; } = new SettingModel();
        public string IP { get { return settingModel.Ip; } }
        public string Port { get {  return settingModel.Port; } }
        public string Id { get { return settingModel.Id;}}
        public string Pw { get { return settingModel.Pw;}}
        public string DbName { get { return settingModel.DbName;}}
        public string TableName { get { return settingModel.TableName; } }
        public string Dic { get { return settingModel.Dic; } }
        public int CompressIndex { get { return settingModel.CompressIndex; } }

        private string Json
        {
            get
            {
                string dic = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BH Soft", "BH Photo download From MSSQL");
                if (Directory.Exists(dic) == false)
                    Directory.CreateDirectory(dic);
                string path = Path.Combine(dic, "settings.json");
                return path;
            }
        }
        public static SettingHelper _instance = null;
        public static SettingHelper Instance
        {
            get
            {
                if(_instance == null )
                {
                    _instance = new SettingHelper();
                    _instance.InitLoad();
                }
                return _instance;
            }
        }

        public void InitLoad()
        {
            if (File.Exists(Json))
            {
                settingModel = JsonConvert.DeserializeObject<SettingModel>(File.ReadAllText(Json));
            }
        }
        public void Save(string Ip, string Port, string Id, string Pw, string DbName, string TableName, string dic, int compressIdx)
        {
            settingModel.Ip = Ip;
            settingModel.Port = Port;
            settingModel.Id = Id;
            settingModel.Pw = Pw;
            settingModel.DbName = DbName;
            settingModel.TableName = TableName;
            settingModel.Dic = dic;
            settingModel.CompressIndex = compressIdx;
            string strJson = JsonConvert.SerializeObject(settingModel);
            File.WriteAllText(Json, strJson, Encoding.UTF8);
        }
    }

    public class SettingModel
    {
        public string Ip { get; set; }="";
        public string Port { get; set; }="";
        public string Id { get; set; }="";
        public string Pw { get; set; }="";
        public string DbName { get; set; }="";
        public string TableName { get; set; } = "";
        public string Dic { get; set; } = "";
        public int CompressIndex { get; set; } = 0;
        public SettingModel()
        {

        }
        public SettingModel(string ip, string port, string id, string pw, string dbName, string tableName, string dic, int compressIndex)
        {
            Ip = ip;
            Port = port;
            Id = id;
            Pw = pw;
            DbName = dbName;
            TableName = tableName;
            Dic = dic;
            CompressIndex = compressIndex;
        }
    }
}
