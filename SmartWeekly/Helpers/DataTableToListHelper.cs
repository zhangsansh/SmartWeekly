using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;

namespace SmartWeekly.Helpers
{
    /// <summary>   
    /// DataTable和List<T>互转   
    /// </summary> 
    public class DataTableToListHelper<T> where T : class, new()
    {
        public static List<T> TableToList(DataTable dt)
        {
            List<T> ts = new List<T>();// 定义集合
            Type type = typeof(T);// 获得此模型的类型
            string tempName = "";
            foreach (DataRow dr in dt.Rows)
            {
                T t = new T();
                // 获得此模型的公共属性
                PropertyInfo[] propertys = t.GetType().GetProperties();
                foreach (PropertyInfo pi in propertys)
                {
                    tempName = pi.Name;
                    if (dt.Columns.Contains(tempName))// 检查DataTable是否包含此列
                    {
                        if (!pi.CanWrite) continue;// 判断此属性是否有Setter

                        object value = dr[tempName];
                        if (value != DBNull.Value)
                            pi.SetValue(t, value, null);
                    }
                }
                ts.Add(t);
            }

            return ts;

        }

        public static DataTable ListToDataTable(List<T> list)
        {
            if (list == null) return null;
            Type type = typeof(T);
            DataTable dt = new DataTable();

            PropertyInfo[] properties = Array.FindAll(type.GetProperties(), p => p.CanRead);//判断此属性是否有Getter
            Array.ForEach(properties, prop =>
            {
                Type colType = prop.PropertyType;
                if (colType.IsGenericType && colType.GetGenericTypeDefinition() == typeof(Nullable<>))
                {
                    colType = colType.GetGenericArguments()[0];
                }
                dt.Columns.Add(prop.Name, colType);
            });//添加到列
            foreach (T t in list)
            {
                DataRow row = dt.NewRow();
                Array.ForEach(properties, prop =>
                {
                    row[prop.Name] = prop.GetValue(t, null) == null ? DBNull.Value : prop.GetValue(t, null);
                });//添加到行
                dt.Rows.Add(row);
            }
            return dt;
        }
    }
}
