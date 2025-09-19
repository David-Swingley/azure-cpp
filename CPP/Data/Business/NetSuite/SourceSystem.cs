using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace CPP.Data.NetSuite
{
    public enum SourceSystem
    {
        [Description("cpp")]
        CPP,

        [Description("multi")]
        Multi,
    }

    public static class SourceSystemExtensions
    {
        public static string ToString(this SourceSystem sourceSystem)
        {
            var field = sourceSystem.GetType().GetField(sourceSystem.ToString());
            var attribute = (DescriptionAttribute)field.GetCustomAttribute(typeof(DescriptionAttribute));

            return attribute == null ? sourceSystem.ToString() : attribute.Description;
        }

        public static SourceSystem FromString(string sourceSystem)
        {
            var map = new Dictionary<string, SourceSystem>();
            foreach (SourceSystem value in Enum.GetValues(typeof(SourceSystem)))
            {
                var field = value.GetType().GetField(value.ToString());
                var attribute = (DescriptionAttribute)field.GetCustomAttribute(typeof(DescriptionAttribute));
                map.Add(attribute.Description, value);
            }
            if (map.TryGetValue(sourceSystem, out var result))
            {
                return result;
            }

            throw new ArgumentException($"Invalid source system: {sourceSystem}");
        }
    }
};