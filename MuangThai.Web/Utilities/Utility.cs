using MuangThai.Web.Models.AppClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace MuangThai.Web.Models
{
    public class Utility
    {
        public static string GetRandom(int maxSize)
        {
            char[] chars = new char[62];
            string code;
            code = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
            chars = code.ToCharArray();
            int size = maxSize;
            byte[] data = new byte[1];
            RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider();
            crypto.GetNonZeroBytes(data);
            size = maxSize;
            data = new byte[size];
            crypto.GetNonZeroBytes(data);
            StringBuilder result = new StringBuilder(size);
            foreach (byte b in data)
            { result.Append(chars[b % (chars.Length - 1)]); }
            return result.ToString();
        }

        public static string SetProvinceTitle(string province, short type)
        {
            if (province.IndexOf("เทพ", StringComparison.Ordinal) >= 0)
            {
                switch (type)
                {
                    case 1:
                        return "แขวง";
                    case 2:
                        return "เขต";
                    default:
                        return "";
                }
            }
            else
            {
                switch (type)
                {
                    case 1:
                        return "ตำบล";
                    case 2:
                        return "อำเภอ";
                    case 3:
                        return "จังหวัด";
                    default:
                        return "";
                }
            }
        }

        public static string SetFullAddress(string houseNo = "", string building = "", string villageNo = "", string villageName = "", string lane = "", string road = "", string subDist = "", string district = "", string province = "", string zipCode = "")
        {
            return string.Format("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}",
                            !string.IsNullOrEmpty(houseNo) ? houseNo : "",
                            !string.IsNullOrEmpty(building) ? " อาคาร" + building : "",
                            !string.IsNullOrEmpty(villageNo) ? " หมู่ที่ " + villageNo : "",
                            !string.IsNullOrEmpty(villageName) ? " หมู่บ้าน" + villageName : "",
                            !string.IsNullOrEmpty(lane) ? " ซอย" + lane : "",
                            !string.IsNullOrEmpty(road) ? " ถนน" + road : "",
                            !string.IsNullOrEmpty(subDist) ? " " + SetProvinceTitle(province, 1) + subDist : "",
                            !string.IsNullOrEmpty(district) ? " " + SetProvinceTitle(province, 2) + district : "",
                            !string.IsNullOrEmpty(province) ? " " + SetProvinceTitle(province, 3) + province : "",
                            !string.IsNullOrEmpty(zipCode) ? " " + zipCode : ""
                        );
        }

        public static string SetThaiBaht(double pAmount)
        {
            if (pAmount == 0)
            {
                return "ศูนย์บาทถ้วน";
            }

            string _integerValue = "";
            string _decimalValue = "";
            string _integerTranslatedText = "";
            string _decimalTranslatedText = "";

            _integerValue = pAmount.ToString("####.00");
            _decimalValue = _integerValue.Split('.')[1];
            _integerValue = _integerValue.Split('.')[0];

            _integerTranslatedText = NumberToText(Convert.ToDouble(_integerValue));

            if (Convert.ToDouble(_decimalValue) != 0)
            {
                _decimalTranslatedText = NumberToText(Convert.ToDouble(_decimalValue));
            }
            else
            {
                _decimalTranslatedText = "";
            }

            if (string.IsNullOrEmpty(_decimalTranslatedText))
            {
                _integerTranslatedText += "บาทถ้วน";
            }
            else
            {
                _integerTranslatedText += "บาท" + _decimalTranslatedText + "สตางค์";
            }

            return _integerTranslatedText;
        }

        private static string NumberToText(double pAmount)
        {
            string[] _numberText = { "", "หนึ่ง", "สอง", "สาม", "สี่", "ห้า", "หก", "เจ็ด", "แปด", "เก้า", "สิบ" };
            string[] _digit = { "", "สิบ", "ร้อย", "พัน", "หมื่น", "แสน", "ล้าน" };
            string _value = "";
            string _aWord = "";
            string _text = "";
            string _numberTranslatedText = "";
            int _length = 0;
            int _digitPosition = 0;

            _value = pAmount.ToString();
            _length = _value.Length - 1;
            for (int i = 0; i <= _length; i++)
            {
                _digitPosition = i - (6 * ((i - 1) / 6));
                _aWord = _value.Substring(_length - i, 1);
                _text = "";
                switch (_digitPosition)
                {
                    case 0:
                        if (_aWord == "1" & _length > 1)
                        {
                            _text = "เอ็ด";
                        }
                        else if (_aWord != "0")
                        {
                            _text = _numberText[Convert.ToInt32(_aWord)];
                        }
                        break;
                    case 1:
                        if (_aWord == "1")
                        {
                            _text = _digit[_digitPosition];
                        }
                        else if (_aWord == "2")
                        {
                            _text = "ยี่" + _digit[_digitPosition];
                        }
                        else if (_aWord != "0")
                        {
                            _text = _numberText[Convert.ToInt32(_aWord)] + _digit[_digitPosition];
                        }
                        break;
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                        if (_aWord != "0")
                        {
                            _text = _numberText[Convert.ToInt32(_aWord)] + _digit[_digitPosition];
                        }
                        break;
                    case 6:
                        if (_aWord == "0")
                        {
                            _text = "ล้าน";
                        }
                        else if (_aWord == "1" & _length - 1 > i)
                        {
                            _text = "เอ็ดล้าน";
                        }
                        else
                        {
                            _text = _numberText[Convert.ToInt32(_aWord)] + _digit[_digitPosition];
                        }
                        break;
                }
                _numberTranslatedText = _text + _numberTranslatedText;
            }

            return _numberTranslatedText;
        }

        public static DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            //Get all the properties by using reflection   
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                //Setting column names as Property names  
                dataTable.Columns.Add(prop.Name);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {

                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }

            return dataTable;
        }

        public static DateTime? ToDateOfYearEN(object data)
        {
            DateTime dateValue;
            DateTime? dateReturn = null;

            string dataDate = Convert.ToString(data);
            if (DateTime.TryParse(dataDate, out dateValue))
            {
                try
                {
                    string[] dataSplit = dataDate.Split('/');
                    dateReturn = Convert.ToDateTime(string.Format("{0}/{1}/{2}", dataSplit[0], dataSplit[1], Convert.ToInt32(dataSplit[2]) + 543));
                }
                catch { }
            }
            return dateReturn;
        }

    }
}