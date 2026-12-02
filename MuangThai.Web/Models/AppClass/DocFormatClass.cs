using MuangThai.Web.Models.DB;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace MuangThai.Web.Models.AppClass
{
    public class DocFormatClass
    {
        public enum TableName
        {
            Agent,
            BrokerPay,
            Broker,
            CarBrand,
            CarModel,
            Customer,
            Insure,
            Package,
            PolicyOrder,
            PolicyType,
            Quotation
        }

        public static string GetDocFormat(TableName tableName)
        {
            LinqDataClassesDataContext db = new LinqDataClassesDataContext();
            List<DocFormatInUseModel> docInUse = new List<DocFormatInUseModel>();
            string docFormatNew = "";
            string docTable = tableName.ToString();

            if (tableName == TableName.Broker)
            {
                docInUse = db.DocFormatMasters.Where(c => c.DocTable.ToLower() == docTable.ToLower())
                        .Select(c => new DocFormatInUseModel
                        {
                            DocTable = c.DocTable,
                            DocFormat = c.DocFormat,
                            StartValue = c.StartValue,
                            NumMonth = c.NumMonth,
                            NumYear = c.NumYear,
                            YearType = c.YearType,
                            FixAuto = c.FixAuto

                        }).ToList();
            }
            else
            {
                docInUse = db.DocFormatInUses.Where(c => c.BrokerID == AppConfig.BrokerID && c.DocTable.ToLower() == docTable.ToLower())
                    .Select(c => new DocFormatInUseModel
                    {
                        DocTable = c.DocTable,
                        DocFormat = c.DocFormat,
                        StartValue = c.StartValue,
                        NumMonth = c.NumMonth,
                        NumYear = c.NumYear,
                        YearType = c.YearType,
                        FixAuto = c.FixAuto

                    }).ToList();
            }
            // --
            if (docInUse.Count == 0)
            {
                var docFormatMaster = from c in db.DocFormatMasters where c.DocTable.ToLower() == docTable.ToLower() select c;
                foreach (var item in docFormatMaster)
                {
                    db.DocFormatInUses.InsertOnSubmit(new DocFormatInUse
                    {
                        BrokerID = AppConfig.BrokerID,
                        DocTable = item.DocTable,
                        DocFormat = item.DocFormat,
                        StartValue = item.StartValue,
                        NumMonth = item.NumMonth,
                        NumYear = item.NumYear,
                        YearType = item.YearType,
                        FixAuto = item.FixAuto
                    });
                    // --
                    db.SubmitChanges();
                    docInUse.Add(new DocFormatInUseModel
                    {
                        DocTable = item.DocTable,
                        DocFormat = item.DocFormat,
                        StartValue = item.StartValue,
                        NumMonth = item.NumMonth,
                        NumYear = item.NumYear,
                        YearType = item.YearType,
                        FixAuto = item.FixAuto
                    });
                }
            }

            // --
            foreach (var item in docInUse)
            {
                if (item.FixAuto == true)
                {
                    string docFormat = item.DocFormat;
                    int startIndex = docFormat.IndexOf("#", StringComparison.Ordinal);
                    if (startIndex != -1)
                    {
                        DateTime dateToday = DateTime.Today;
                        string year = "0000";
                        switch (item.YearType)
                        {
                            //case "T":
                            //    year = dateToday.ToString("yyyy", new CultureInfo("en-US"));
                            //    break;
                            case "E":
                                year = dateToday.ToString("yyyy", new CultureInfo("en-US"));
                                break;
                            default:
                                year = dateToday.ToString("yyyy", new CultureInfo("th-TH"));
                                break;
                        }

                        string month = dateToday.Month.ToString("00");
                        int monthIndex = docFormat.ToLower().IndexOf("mm", StringComparison.Ordinal);
                        int yearIndex = docFormat.ToLower().IndexOf("yyyy", StringComparison.Ordinal);
                        if (yearIndex < 0)
                        {
                            yearIndex = docFormat.ToLower().IndexOf("yy", StringComparison.Ordinal);
                        }


                        int startValue = item.StartValue;
                        if (monthIndex > -1 && month != item.NumMonth)
                        {
                            startValue = 1;
                        }
                        else if (monthIndex == -1 && yearIndex > -1 && year.Substring(year.Length - 2, 2) != item.NumYear)
                        {
                            startValue = 1;
                        }
                        else
                        {
                            startValue += 1;
                        }

                        docFormat = docFormat.Replace("yyyy", year).Replace("yy", year.Substring(year.Length - 2, 2)).Replace("mm", month);
                        int lenFormat = docFormat.Length;
                        int numEnd = 1;
                        for (int i = startIndex; i < (lenFormat - 1); i++)
                        {
                            if (docFormat.Substring(startIndex + numEnd, 1) == "#")
                            {
                                numEnd++;
                            }
                            else
                            {
                                goto endFor;
                            }
                        }
                        endFor:;

                        docFormatNew = docFormat.Substring(0, startIndex);
                        if (startValue.ToString().Length < numEnd)
                        {
                            int leng = startValue.ToString().Length;
                            while (leng < numEnd)
                            {
                                docFormatNew += "0";
                                leng++;
                            }
                        }
                        docFormatNew += startValue.ToString();
                        docFormatNew += docFormat.Substring(startIndex + numEnd, lenFormat - docFormatNew.ToString().Length);
                    }
                }
            }
            return docFormatNew;
        }

        public static void SetDocFormatUpdate(LinqDataClassesDataContext db, TableName tableName)
        {
            List<DocFormatInUseModel> docResult = new List<DocFormatInUseModel>();
            string docTable = tableName.ToString();

            if (tableName == TableName.Broker)
            {
                docResult = db.DocFormatMasters.Where(c => c.DocTable.ToLower() == docTable.ToLower())
                    .Select(c => new DocFormatInUseModel
                    {
                        DocTable = c.DocTable,
                        DocFormat = c.DocFormat,
                        StartValue = c.StartValue,
                        NumMonth = c.NumMonth,
                        NumYear = c.NumYear,
                        YearType = c.YearType,
                        FixAuto = c.FixAuto
                    }).ToList();
            }
            else
            {
                docResult = db.DocFormatInUses.Where(c => c.BrokerID == AppConfig.BrokerID && c.DocTable.ToLower() == docTable.ToLower())
                    .Select(c => new DocFormatInUseModel
                    {
                        DocTable = c.DocTable,
                        DocFormat = c.DocFormat,
                        StartValue = c.StartValue,
                        NumMonth = c.NumMonth,
                        NumYear = c.NumYear,
                        YearType = c.YearType,
                        FixAuto = c.FixAuto
                    }).ToList();
            }


            foreach (var item in docResult)
            {
                if (item.FixAuto == true)
                {
                    string docFormat = item.DocFormat;
                    string year = "0000";
                    string month = DateTime.Today.Month.ToString("00");
                    switch (item.YearType)
                    {
                        case "E":
                            year = (DateTime.Today).ToString("yyyy", CultureInfo.CreateSpecificCulture("en-US"));
                            break;
                        default:
                            year = (DateTime.Today).ToString("yyyy", CultureInfo.CreateSpecificCulture("th-TH"));
                            break;
                    }

                    int monthIndex = docFormat.ToLower().IndexOf("mm", StringComparison.Ordinal);
                    int yearIndex = docFormat.ToLower().IndexOf("yyyy", StringComparison.Ordinal);
                    if (yearIndex < 0)
                    {
                        yearIndex = docFormat.ToLower().IndexOf("yy", StringComparison.Ordinal);
                    }

                    int startValue = item.StartValue;
                    string docMonth = item.NumMonth;
                    string docYear = item.NumYear;
                    if ((monthIndex > -1 && month != item.NumMonth) || (monthIndex == -1 && yearIndex > -1 && year.Substring(year.Length - 2, 2) != item.NumYear))
                    //if ((monthIndex > -1 && month != item.NumMonth) || (monthIndex > -1 && yearIndex > -1 && year.Substring(year.Length - 2, 2) != item.NumYear))
                    {
                        startValue = 1;
                        docMonth = month;
                        docYear = year.Substring(year.Length - 2, 2);
                    }
                    else
                    {
                        startValue++;
                    }

                    if (tableName == TableName.Broker)
                    {
                        var result = db.DocFormatMasters.Where(c => c.DocTable.ToLower() == docTable.ToLower()).FirstOrDefault();
                        result.StartValue = startValue;
                        result.NumMonth = docMonth;
                        result.NumYear = docYear;
                    }
                    else
                    {
                        var result = db.DocFormatInUses.Where(c => c.BrokerID == AppConfig.BrokerID && c.DocTable.ToLower() == docTable.ToLower()).FirstOrDefault();
                        result.StartValue = startValue;
                        result.NumMonth = docMonth;
                        result.NumYear = docYear;
                    }
                    db.SubmitChanges();
                }
            }
        }

    }
}