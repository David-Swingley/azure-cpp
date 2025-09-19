using System;
using System.Threading.Tasks;

using CPP.Data.Business.AddressGroups;
using CPP.Data.Business.Billing;
using CPP.Data.Business.BillingTerms;
using CPP.Data.Business.CustomerEmployeePDFs;
using CPP.Data.Business.CustomerLogins;
using CPP.Data.Business.Customers;
using CPP.Data.Business.Items;
using CPP.Data.Business.Locations;
using CPP.Data.Business.Logs;
using CPP.Data.Business.Lookups;
using CPP.Data.Business.MultiOrder;
using CPP.Data.Business.NetSuite;
using CPP.Data.Business.PDFShipments;
using CPP.Data.Business.Pricing;
using CPP.Data.Business.Returns;
using CPP.Data.Business.Roles;
using CPP.Data.Business.Security;
using CPP.Data.Business.Sessions;
using CPP.Data.Business.ShipmentQueues;
using CPP.Data.Business.Shipments;
using CPP.Data.Business.ShippedOrders;
using CPP.Data.Business.Tasks;
using CPP.Data.Business.Users;
using CPP.Data.NetSuite;

namespace CPP.Data
{
    public interface IDataService
    {
        public LookupsRepo Lookups { get; }

        public CustomerRepo Customers { get; }

        public UserRepo Users { get; }

        public RoleRepo Roles { get; }

        public SecurityRepo Security { get; }

        public SessionRepo Session { get; }

        public ItemRepo Items { get; }

        public ItemGroupRepo ItemGroups { get; }

        public AutoItemRepo AutoItems { get; }

        public LocationRepo Locations { get; }

        public ShippedOrderRepo ShippedOrders { get; }

        public ShipmentRepo Shipments { get; }

        public ShipmentQueueRepo ShipmentQueues { get; }

        public ReturnRepo Returns { get; }

        public TaskRepo Tasks { get; }

        public CustomerLoginRepo Logins { get; }

        public MultiOrderItemRepo MultiOrderItems { get; }

        public MultiOrderAutoItemRepo MultiOrderAutoItems { get; }

        public MultiOrderRepo MultiOrders { get; }

        public BillingRepo Billing { get; }

        public PricingRepo Pricing { get; }

        public NetSuiteRepo NetSuite { get; }

        public PDFShipmentRepo PDFShipments { get; }

        public CustomerEmployeePDFRepo EmployeePDFs { get; }

        public EmailLogRepo EmailLogs { get; }

        public BillingTermRepo BillingTerms { get; }

        public NotificationHistoryRepo NotificationHistory { get; }

        public AddressGroupRepo AddressGroups { get; }

        public IOrderExternalUpdate GetOrderRepo(SourceSystem sourceSystem);
    }

    public interface IOrderExternalUpdate
    {
        public Task<bool> UpdateTrackingNumbersByOrderId(int orderId, string trackingNumber);

        public Task<bool> UpdateInvoiceNumbersByOrderId(int orderId, string invoiceNumber);
        
        public Task<bool> OrderExists(int orderId);
    }

    public class DataService : IDataService
    {
        public DataService(
            LookupsRepo lookups,
            CustomerRepo customers,
            UserRepo users,
            RoleRepo roles,
            SecurityRepo security,
            ItemRepo items,
            ItemGroupRepo itemGroups,
            AutoItemRepo autoItems,
            ReturnRepo returns,
            SessionRepo session,
            LocationRepo locations,
            TaskRepo tasks,
            ShippedOrderRepo shippedOrders,
            ShipmentRepo shipments,
            ShipmentQueueRepo shipmentQueues,
            CustomerLoginRepo logins,
            MultiOrderItemRepo multiOrderItems,
            MultiOrderAutoItemRepo multipleOrderAutoItems,
            MultiOrderRepo multiOrders,
            BillingRepo billing,
            PricingRepo pricing,
            NetSuiteRepo netSuite,
            PDFShipmentRepo pdfShipments,
            CustomerEmployeePDFRepo employeePDFs,
            EmailLogRepo emailLogs,
            BillingTermRepo billingTerms,
            NotificationHistoryRepo notificationHistory,
            AddressGroupRepo addressGroups)
        {
            Lookups = lookups;
            Customers = customers;
            Users = users;
            Roles = roles;
            Security = security;
            Items = items;
            ItemGroups = itemGroups;
            AutoItems = autoItems;
            Returns = returns;
            Session = session;
            Locations = locations;
            Tasks = tasks;
            ShippedOrders = shippedOrders;
            Shipments = shipments;
            ShipmentQueues = shipmentQueues;
            Logins = logins;
            MultiOrderItems = multiOrderItems;
            MultiOrderAutoItems = multipleOrderAutoItems;
            MultiOrders = multiOrders;
            Billing = billing;
            Pricing = pricing;
            NetSuite = netSuite;
            PDFShipments = pdfShipments;
            EmployeePDFs = employeePDFs;
            EmailLogs = emailLogs;
            BillingTerms = billingTerms;
            NotificationHistory = notificationHistory;
            AddressGroups = addressGroups;
        }

        public LookupsRepo Lookups { get; }

        public CustomerRepo Customers { get; }

        public UserRepo Users { get; }

        public RoleRepo Roles { get; }

        public SecurityRepo Security { get; }

        public ItemRepo Items { get; }

        public ItemGroupRepo ItemGroups { get; }

        public AutoItemRepo AutoItems { get; }

        public ReturnRepo Returns { get; }

        public SessionRepo Session { get; }

        public LocationRepo Locations { get; }

        public TaskRepo Tasks { get; }

        public ShippedOrderRepo ShippedOrders { get; }

        public ShipmentRepo Shipments { get; }

        public ShipmentQueueRepo ShipmentQueues { get; }

        public CustomerLoginRepo Logins { get; }

        public MultiOrderItemRepo MultiOrderItems { get; }

        public MultiOrderAutoItemRepo MultiOrderAutoItems { get; }

        public MultiOrderRepo MultiOrders { get; }

        public BillingRepo Billing { get; }

        public PricingRepo Pricing { get; }

        public NetSuiteRepo NetSuite { get; }

        public PDFShipmentRepo PDFShipments { get; }

        public CustomerEmployeePDFRepo EmployeePDFs { get; }

        public EmailLogRepo EmailLogs { get; }

        public BillingTermRepo BillingTerms { get; }

        public NotificationHistoryRepo NotificationHistory { get; }

        public AddressGroupRepo AddressGroups { get; }

        public IOrderExternalUpdate GetOrderRepo(SourceSystem sourceSystem)
        {
            return sourceSystem switch
            {
                SourceSystem.CPP => ShippedOrders,
                SourceSystem.Multi => MultiOrders,
                _ => throw new ArgumentException("Invalid source system."),
            };
        }
    }
}
