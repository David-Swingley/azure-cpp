using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;

namespace CPP.Data.Business.Customers
{
    public enum InvoiceFrequency
    {
        [Description("Daily")]
        Daily = 1,

        [Description("Monthly")]
        Monthly = 2,
    }

    public static class InvoiceFrequencyExtensions
    {
        public static InvoiceFrequency ToInvoiceFrequencyEnum(this byte invoiceFrequency)
        {
            return (InvoiceFrequency) invoiceFrequency;
        }

        public static InvoiceFrequency? ToInvoiceFrequencyEnum(this byte? invoiceFrequency)
        {
            if (!invoiceFrequency.HasValue)
            {
                return null;
            }

            return (InvoiceFrequency)invoiceFrequency.Value;
        }

        public static byte ToByte(this InvoiceFrequency invoiceFrequency)
        {
            return (byte) invoiceFrequency;
        }

        public static byte? ToByte(this InvoiceFrequency? invoiceFrequency)
        {
            if (!invoiceFrequency.HasValue)
            {
                return null;
            }

            return (byte) invoiceFrequency.Value;
        }

        public static string ToStringCustom(this InvoiceFrequency invoiceFrequency)
        {
            var field = invoiceFrequency.GetType().GetField(invoiceFrequency.ToString());
            var attribute = (DescriptionAttribute)field.GetCustomAttribute(typeof(DescriptionAttribute));

            return attribute == null ? string.Empty : attribute.Description;
        }

        public static InvoiceFrequency? ToInvoiceFrequencyEnum(this string invoiceFrequency)
        {
            var map = new Dictionary<string, InvoiceFrequency>();
            foreach (InvoiceFrequency value in Enum.GetValues(typeof(InvoiceFrequency)))
            {
                var field = value.GetType().GetField(value.ToString());
                var attribute = (DescriptionAttribute)field.GetCustomAttribute(typeof(DescriptionAttribute));
                map.Add(attribute.Description, value);
            }
            if (map.TryGetValue(invoiceFrequency, out var result))
            {
                return result;
            }

            return null;
        }
    }
};