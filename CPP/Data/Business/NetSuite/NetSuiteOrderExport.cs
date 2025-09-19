using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

using CPP.Data.Business.NetSuite;
using CPP.Data.Business.Validation;

using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace CPP.Data.Business.NetSuite
{
    public class NetSuiteOrderExport
    {
        public const string OrderTypeInitial = "initial";
        public const string OrderTypeReplacement = "replacement";
        public const string OrderTypeRevision = "revision";
        public const string OrderTypeECompliance = "ecompliance";
        public const string OrderTypeRenewal = "renewal";
        public const string OrderTypeReship = "reship";
        public const string OrderTypeRebill = "rebill";

        public static readonly string[] OrderTypes =
        {
            OrderTypeInitial,
            OrderTypeReplacement,
            OrderTypeRevision,
            OrderTypeECompliance,
            OrderTypeRenewal,
            OrderTypeReship,
            OrderTypeRebill,
        };

        [Range(0, long.MaxValue)]
        public long? LocationId { get; set; } = 0;
        
        public virtual string CPPCustId { get; set; }
        
        [Range(0, 2)]
        public virtual byte? Status { get; set; }
        
        [DataType(DataType.Date)]
        public DateTime? LocationStartDate { get; set; }
        
        [DataType(DataType.Date)]
        public virtual DateTime? SubscriptionStartDate { get; set; }
        
        [DataType(DataType.Date)]
        public virtual DateTime? SubscriptionEndDate { get; set; }
        
        [MaxLength(20)]
        public string? InvoiceNumber { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ShipLaterDate { get; set; }
        
        [DataType(DataType.Date)]
        public DateTime? TransactionDate { get; set; }
        
        [Range(1, 9)]
        public virtual string PlanYear { get; set; }
        
        [Required]
        [MinLength(1)]
        [MaxLength(150)]
        public string? Name { get; set; }
        
        [MaxLength(100)]
        public string? Attention { get; set; }
        
        [Required]
        [MinLength(1)]
        [MaxLength(100)]
        public string? Address1 { get; set; }
        
        [MaxLength(100)]
        public string? Address2 { get; set; }
        
        [Required]
        [MinLength(1)]
        [MaxLength(50)]
        public string? City { get; set; }
        
        [Required]
        [MinLength(2)]
        [MaxLength(2)]
        public string? State { get; set; }
        
        [Required]
        [MinLength(4)]
        [MaxLength(10)]
        public string? Zip { get; set; }
        
        [MaxLength(30)]
        public string? Phone { get; set; }
        
        [ShipMethodValidation]
        public virtual string ShipMethod { get; set; }
        
        public decimal? ShippingCost { get; set; }
        
        [MaxLength(255)]
        public string? SpecialInstructions { get; set; }
        
        [MaxLength(50)]
        public string? SalesRep { get; set; }
        
        public string? PurchaseOrder { get; set; }
        
        [MaxLength(10)]
        public string? CustomCode { get; set; }
        
        public string? AddressGroup { get; set; }
        
        public string? BillToEmail { get; set; }
        
        public string? EmailCC1 { get; set; }
        
        public string? EmailCC2 { get; set; }
        
        public string? EmailCC3 { get; set; }
        
        public string? EmailCC4 { get; set; }
        
        public string? EmailCC5 { get; set; }
        
        public string? InvoiceFrequency { get; set; }
        
        public string? InstallmentFrequency { get; set; }
        
        public string? ByLocation { get; set; }
        
        public string? ByAddressGroup { get; set; }
        
        public string? ByPurchaseOrder { get; set; }
        
        public string? TermsCode { get; set; }
        
        [DataType(DataType.Date)]
        public DateTime? SubscriptionEndDateEntered { get; set; }
        
        [DataType(DataType.Date)]
        public DateTime? InactiveDate { get; set; }
        
        public string? ManualUpload { get; set; }
        
        public string? Memo { get; set; }
        
        public Dictionary<int, NetSuiteOrderItemExport> Items { get; set; } = new();
        
        public long? ShippedOrderId { get; set; }
        
        public string? SourceSystem { get; set; }
        
        public string? OrderType { get; set;}
    }

    public class NetSuiteOrderExportMap<T> : ClassMap<T> where T : NetSuiteOrderExport
    {
        public Dictionary<int, Dictionary<int, NetSuiteOrderItemExport>> OrderItemsRegistry = new();

        public NetSuiteOrderExportMap() {
            MapColumns<T>();
        }

        public void MapColumns<T>()
        {
            Map(m => m.LocationId).Index(1);
            Map(m => m.CPPCustId);
            Map(m => m.Status);
            Map(m => m.LocationStartDate).TypeConverterOption.Format("MM/dd/yyyy", "M/d/yyyy");
            Map(m => m.SubscriptionStartDate).TypeConverterOption.Format("MM/dd/yyyy", "M/d/yyyy");
            Map(m => m.SubscriptionEndDate).TypeConverterOption.Format("MM/dd/yyyy", "M/d/yyyy");
            Map(m => m.InvoiceNumber);
            Map(m => m.ShipLaterDate).TypeConverterOption.Format("MM/dd/yyyy", "M/d/yyyy");
            Map(m => m.TransactionDate).TypeConverterOption.Format("MM/dd/yyyy", "M/d/yyyy");
            Map(m => m.PlanYear);
            Map(m => m.Name);
            Map(m => m.Attention);
            Map(m => m.Address1);
            Map(m => m.Address2);
            Map(m => m.City);
            Map(m => m.State);
            Map(m => m.Zip).TypeConverter(new ZipOutputConverter());
            Map(m => m.Phone);
            Map(m => m.ShipMethod);
            Map(m => m.ShippingCost);
            Map(m => m.SpecialInstructions);
            Map(m => m.SalesRep);
            Map(m => m.PurchaseOrder);
            Map(m => m.CustomCode);
            Map(m => m.AddressGroup);
            Map(m => m.SubscriptionEndDateEntered).TypeConverterOption.Format("MM/dd/yyyy", "M/d/yyyy");
            Map(m => m.Memo);
            for (int k = 1; k <= 200; k++)
            {
                int j = k;
                Map(m => m.Items, useExistingMap: false).Name($"Qty{j}").TypeConverter(new NetSuiteOrderItemsConverter(OrderItemsRegistry));
                Map(m => m.Items, useExistingMap: false).Name($"Item{j}").TypeConverter(new NetSuiteOrderItemsConverter(OrderItemsRegistry));
                Map(m => m.Items, useExistingMap: false).Name($"Desc{j}").TypeConverter(new NetSuiteOrderItemsConverter(OrderItemsRegistry));
                Map(m => m.Items, useExistingMap: false).Name($"Price{j}").TypeConverter(new NetSuiteOrderItemsConverter(OrderItemsRegistry));
            }
            Map(m => m.BillToEmail);
            Map(m => m.EmailCC1);
            Map(m => m.EmailCC2);
            Map(m => m.EmailCC3);
            Map(m => m.EmailCC4);
            Map(m => m.EmailCC5);
            Map(m => m.InvoiceFrequency);
            Map(m => m.InstallmentFrequency);
            Map(m => m.ByLocation);
            Map(m => m.ByAddressGroup);
            Map(m => m.ByPurchaseOrder);
            Map(m => m.TermsCode);
            Map(m => m.InactiveDate).TypeConverterOption.Format("MM/dd/yyyy", "M/d/yyyy");
            Map(m => m.ManualUpload);
            Map(m => m.ShippedOrderId);
            Map(m => m.SourceSystem);
            Map(m => m.OrderType);
        }
    }
}

public class ZipOutputConverter : ITypeConverter {
    public object ConvertFromString(string text, IReaderRow row, MemberMapData memberMapData) {
        return text;
    }
    public string ConvertToString(
        object? value,
        IWriterRow row,
        MemberMapData memberMapData) {

        if (value?.ToString().Length == 4) {
            return "0" + (value?.ToString() ?? string.Empty);
        }
        else {
            return value?.ToString() ?? string.Empty;
        }
    }
}

public class NetSuiteOrderItemsConverter : ITypeConverter
{
    public List<string> AllowedProperties = new List<string> { "Qty", "Item", "Desc", "Price" };

    public Dictionary<int, Dictionary<int, NetSuiteOrderItemExport>> OrderItemsRegistry;
    
    public NetSuiteOrderItemsConverter(Dictionary<int, Dictionary<int, NetSuiteOrderItemExport>> orderItemsRegistry)
    {
        OrderItemsRegistry = orderItemsRegistry;
    }
    
    public object? ConvertFromString(string? text, IReaderRow row, MemberMapData memberMapData)
    {
        var columnIndex = row.CurrentIndex;
        var columnName = row.HeaderRecord?[columnIndex];
        var rowIndex = row.Context.Parser?.Row ?? 0;
        
        Dictionary<int, NetSuiteOrderItemExport> items = new();
        if (OrderItemsRegistry.TryGetValue(rowIndex, out var value))
        {
            items = value;
        }
        OrderItemsRegistry.TryAdd(rowIndex, items);
        
        if (columnName == null)
        {
            return items;
        }
        var regex = new Regex(@"([a-zA-Z]+)(\d+)"); 
        var match = regex.Match(columnName);
        if (!match.Success)
        {
            return items;
        }
        var index = int.Parse(match.Groups[2].Value);
        var propertyName = match.Groups[1].Value;

        var sku = row.GetField<string>($"Item{index}");
        if (propertyName != "Qty" || string.IsNullOrEmpty(sku))
        {
            return items;
        }
        
        if (!items.ContainsKey(index))
        {
            items.Add(index, new NetSuiteOrderItemExport());
        }
        var item = items[index];
        
        item.Item = sku;
        item.Qty = int.TryParse(row.GetField($"Qty{index}"), out int qty) ? qty : 0;
        item.Desc = row.GetField<string>($"Desc{index}");
        item.Price = decimal.TryParse(row.GetField($"Price{index}"), out decimal price) ? price : 0;

        return items;
    }

    public string ConvertToString(object value, IWriterRow row, MemberMapData memberMapData)
    {
        var columnIndex = row.Index;
        var regex = new Regex(@"([a-zA-Z]+)(\d+)");
        var columnName = row.HeaderRecord?[columnIndex];
        if (columnName == null)
        {
            return "";
        }
        var match = regex.Match(columnName);
        if (!match.Success) {
            return null;
        }
        var index = int.Parse(match.Groups[2].Value);
        var propertyName = match.Groups[1].Value;
        
        var allowedProperties = new List<string> { "Qty", "Item", "Desc", "Price" };
        
        if (AllowedProperties.Contains(propertyName) == false) {
            return "";
        }
        
        var items = value as Dictionary<int, NetSuiteOrderItemExport>;
        if (items == null || items.ContainsKey(index) == false) {
            return "";
        }
        
        var item = items[index];

        return propertyName switch
        {
            "Qty" => item.Qty.ToString(),
            "Item" => item.Item,
            "Desc" => item.Desc,
            "Price" => item.Price.ToString(),
            _ => ""
        };
    }
}