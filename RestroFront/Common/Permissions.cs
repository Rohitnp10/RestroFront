using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManagementSystem.Web.Common;

public static class Permissions
{
    public static class Dashboard
    {
        public const string View = "Dashboard.View";
    }

    #region Company Setup

    public static class Company
    {
        public const string View = "Company.View";
        public const string Create = "Company.Create";
        public const string Edit = "Company.Edit";
        public const string Delete = "Company.Delete";
    }

    public static class Branch
    {
        public const string View = "Branch.View";
        public const string Create = "Branch.Create";
        public const string Edit = "Branch.Edit";
        public const string Delete = "Branch.Delete";
    }

    public static class Outlet
    {
        public const string View = "Outlet.View";
        public const string Create = "Outlet.Create";
        public const string Edit = "Outlet.Edit";
        public const string Delete = "Outlet.Delete";
    }

    public static class Setting
    {
        public const string View = "Setting.View";
        public const string Edit = "Setting.Edit";
    }

    public static class NumberSequence
    {
        public const string View = "NumberSequence.View";
        public const string Edit = "NumberSequence.Edit";
    }

    #endregion

    #region Menu Management

    public static class MenuHeader
    {
        public const string View = "MenuHeader.View";
        public const string Create = "MenuHeader.Create";
        public const string Edit = "MenuHeader.Edit";
        public const string Delete = "MenuHeader.Delete";
    }

    public static class Menu
    {
        public const string View = "Menu.View";
        public const string Create = "Menu.Create";
        public const string Edit = "Menu.Edit";
        public const string Delete = "Menu.Delete";
    }

    public static class MenuVariation
    {
        public const string View = "MenuVariation.View";
        public const string Create = "MenuVariation.Create";
        public const string Edit = "MenuVariation.Edit";
        public const string Delete = "MenuVariation.Delete";
    }

    public static class MenuAddons
    {
        public const string View = "MenuAddons.View";
        public const string Create = "MenuAddons.Create";
        public const string Edit = "MenuAddons.Edit";
        public const string Delete = "MenuAddons.Delete";
    }

    public static class MenuAddonMapping
    {
        public const string View = "MenuAddonMapping.View";
        public const string Create = "MenuAddonMapping.Create";
        public const string Edit = "MenuAddonMapping.Edit";
        public const string Delete = "MenuAddonMapping.Delete";
    }

    public static class MenuTopping
    {
        public const string View = "MenuTopping.View";
        public const string Create = "MenuTopping.Create";
        public const string Edit = "MenuTopping.Edit";
        public const string Delete = "MenuTopping.Delete";
    }

    public static class MenuToppingMapping
    {
        public const string View = "MenuToppingMapping.View";
        public const string Create = "MenuToppingMapping.Create";
        public const string Edit = "MenuToppingMapping.Edit";
        public const string Delete = "MenuToppingMapping.Delete";
    }

    public static class HappyHourRule
    {
        public const string View = "HappyHourRule.View";
        public const string Create = "HappyHourRule.Create";
        public const string Edit = "HappyHourRule.Edit";
        public const string Delete = "HappyHourRule.Delete";
    }

    #endregion

    #region POS

    public static class Tables
    {
        public const string View = "Tables.View";
        public const string Create = "Tables.Create";
        public const string Edit = "Tables.Edit";
        public const string Delete = "Tables.Delete";
    }

    public static class Orders
    {
        public const string View = "Orders.View";
        public const string Create = "Orders.Create";
        public const string Edit = "Orders.Edit";
        public const string Delete = "Orders.Delete";
        public const string Cancel = "Orders.Cancel";
        public const string Serve = "Orders.Serve";
        public const string TakeOrder = "Orders.TakeOrder";
        public const string PrintOrder = "Orders.PrintOrder";
    }

    public static class Bill
    {
        public const string View = "Bill.View";
        public const string Create = "Bill.Create";
        public const string Edit = "Bill.Edit";
        public const string Delete = "Bill.Delete";
        public const string Print = "Bill.Print";
        public const string Reprint = "Bill.Reprint";
        public const string Sync = "Bill.Sync";
    }

    public static class AdvanceReceipt
    {
        public const string View = "AdvanceReceipt.View";
        public const string Create = "AdvanceReceipt.Create";
        public const string Edit = "AdvanceReceipt.Edit";
        public const string Delete = "AdvanceReceipt.Delete";
    }

    public static class ReceivableReceipt
    {
        public const string View = "ReceivableReceipt.View";
        public const string Create = "ReceivableReceipt.Create";
        public const string Edit = "ReceivableReceipt.Edit";
        public const string Delete = "ReceivableReceipt.Delete";
    }

    public static class SalesReturn
    {
        public const string View = "SalesReturn.View";
        public const string Create = "SalesReturn.Create";
        public const string Edit = "SalesReturn.Edit";
        public const string Delete = "SalesReturn.Delete";
    }

    public static class OrderReturn
    {
        public const string View = "OrderReturn.View";
        public const string Create = "OrderReturn.Create";
        public const string Edit = "OrderReturn.Edit";
        public const string Delete = "OrderReturn.Delete";
    }

    #endregion

    #region Purchase

    public static class Supplier
    {
        public const string View = "Supplier.View";
        public const string Create = "Supplier.Create";
        public const string Edit = "Supplier.Edit";
        public const string Delete = "Supplier.Delete";
    }

    public static class Purchase
    {
        public const string View = "Purchase.View";
        public const string Create = "Purchase.Create";
        public const string Edit = "Purchase.Edit";
        public const string Delete = "Purchase.Delete";
    }

    public static class PurchaseExpense
    {
        public const string View = "PurchaseExpense.View";
        public const string Create = "PurchaseExpense.Create";
        public const string Edit = "PurchaseExpense.Edit";
        public const string Delete = "PurchaseExpense.Delete";
    }

    #endregion

    #region Accounting

    public static class Expense
    {
        public const string View = "Expense.View";
        public const string Create = "Expense.Create";
        public const string Edit = "Expense.Edit";
        public const string Delete = "Expense.Delete";
    }

    public static class SupplierExpense
    {
        public const string View = "SupplierExpense.View";
        public const string Create = "SupplierExpense.Create";
        public const string Edit = "SupplierExpense.Edit";
        public const string Delete = "SupplierExpense.Delete";
    }

    public static class Debtor
    {
        public const string View = "Debtor.View";
        public const string Create = "Debtor.Create";
        public const string Edit = "Debtor.Edit";
        public const string Delete = "Debtor.Delete";
    }

    public static class OpeningBalance
    {
        public const string View = "OpeningBalance.View";
        public const string Create = "OpeningBalance.Create";
        public const string Edit = "OpeningBalance.Edit";
        public const string Delete = "OpeningBalance.Delete";
    }

    #endregion

    #region HR

    public static class Staff
    {
        public const string View = "Staff.View";
        public const string Create = "Staff.Create";
        public const string Edit = "Staff.Edit";
        public const string Delete = "Staff.Delete";
    }

    #endregion

    #region Masters

    public static class Color
    {
        public const string View = "Color.View";
        public const string Create = "Color.Create";
        public const string Edit = "Color.Edit";
        public const string Delete = "Color.Delete";
    }

    public static class PaymentOptions
    {
        public const string View = "PaymentOptions.View";
        public const string Create = "PaymentOptions.Create";
        public const string Edit = "PaymentOptions.Edit";
        public const string Delete = "PaymentOptions.Delete";
    }

    public static class PosCard
    {
        public const string View = "PosCard.View";
        public const string Create = "PosCard.Create";
        public const string Edit = "PosCard.Edit";
        public const string Delete = "PosCard.Delete";
    }

    public static class Epay
    {
        public const string View = "Epay.View";
        public const string Create = "Epay.Create";
        public const string Edit = "Epay.Edit";
        public const string Delete = "Epay.Delete";
    }

    public static class TokenType
    {
        public const string View = "TokenType.View";
        public const string Create = "TokenType.Create";
        public const string Edit = "TokenType.Edit";
        public const string Delete = "TokenType.Delete";
    }

    public static class Bank
    {
        public const string View = "Bank.View";
        public const string Create = "Bank.Create";
        public const string Edit = "Bank.Edit";
        public const string Delete = "Bank.Delete";
    }

    public static class BankInOut
    {
        public const string View = "BankInOut.View";
        public const string Create = "BankInOut.Create";
        public const string Edit = "BankInOut.Edit";
        public const string Delete = "BankInOut.Delete";
    }

    public static class CashInOut
    {
        public const string View = "CashInOut.View";
        public const string Create = "CashInOut.Create";
        public const string Edit = "CashInOut.Edit";
        public const string Delete = "CashInOut.Delete";
    }

    public static class MenuCard
    {
        public const string View = "MenuCard.View";
        public const string Create = "MenuCard.Create";
        public const string Edit = "MenuCard.Edit";
        public const string Delete = "MenuCard.Delete";
        public const string Download = "MenuCard.Download";
    }

    public static class MenuImport
    {
        public const string View = "MenuImport.View";
        public const string Create = "MenuImport.Create";
        public const string Edit = "MenuImport.Edit";
        public const string Delete = "MenuImport.Delete";
    }

    public static class IrdAliaImport
    {
        public const string View = "IrdAliaImport.View";
        public const string Create = "IrdAliaImport.Create";
        public const string Edit = "IrdAliaImport.Edit";
        public const string Delete = "IrdAliaImport.Delete";
    }

    #endregion

    #region Printer

    public static class Printer
    {
        public const string View = "Printer.View";
        public const string Create = "Printer.Create";
        public const string Edit = "Printer.Edit";
        public const string Delete = "Printer.Delete";
    }

    public static class PrintAgentDevice
    {
        public const string View = "PrintAgentDevice.View";
        public const string Create = "PrintAgentDevice.Create";
        public const string Edit = "PrintAgentDevice.Edit";
        public const string Delete = "PrintAgentDevice.Delete";
    }

    public static class PrintJob
    {
        public const string View = "PrintJob.View";
    }

    public static class BillPrintHistory
    {
        public const string View = "BillPrintHistory.View";
    }

    #endregion

    #region Security

    public static class User
    {
        public const string View = "User.View";
        public const string Create = "User.Create";
        public const string Edit = "User.Edit";
        public const string Delete = "User.Delete";
    }

    public static class Role
    {
        public const string View = "Role.View";
        public const string Create = "Role.Create";
        public const string Edit = "Role.Edit";
        public const string Delete = "Role.Delete";
    }

    public static class Permission
    {
        public const string View = "Permission.View";
    }

    public static class RolePermission
    {
        public const string View = "RolePermission.View";
        public const string Create = "RolePermission.Create";
        public const string Edit = "RolePermission.Edit";
        public const string Delete = "RolePermission.Delete";
    }

    public static class UserPermission
    {
        public const string View = "UserPermission.View";
        public const string Create = "UserPermission.Create";
        public const string Edit = "UserPermission.Edit";
        public const string Delete = "UserPermission.Delete";
    }

    #endregion

    #region Reports

    public static class Reports
    {
        public const string Dashboard = "Reports.Dashboard";
        public const string DailySales = "Reports.DailySales";
        public const string Cashier = "Reports.Cashier";
        public const string SalesSummary = "Reports.SalesSummary";
        public const string SalesRegister = "Reports.SalesRegister";
        public const string SalesDetail = "Reports.SalesDetail";
        public const string ItemSales = "Reports.ItemSales";
        public const string CancelledItems = "Reports.CancelledItems";
        public const string Purchase = "Reports.Purchase";
        public const string Expense = "Reports.Expense";
        public const string DayBook = "Reports.DayBook";
        public const string SupplierLedger = "Reports.SupplierLedger";
        public const string DebtorLedger = "Reports.DebtorLedger";
        public const string Vat = "Reports.Vat";
        public const string Bank = "Reports.Bank";
        public const string Bill = "Reports.Bill";
        public const string IrdReport = "Reports.IrdReport";
        public const string SalesReport = "Reports.SalesReport";
    }

    #endregion

    #region Logs

    public static class AuditLogs
    {
        public const string View = "AuditLogs.View";
    }

    public static class LogErrors
    {
        public const string View = "LogErrors.View";
    }

    #endregion
}