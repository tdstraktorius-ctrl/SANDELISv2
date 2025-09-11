namespace Domain.Constants
{
    public static class Permissions
    {
        public static class Products
        {
            public const string View = "products:view";
            public const string Create = "products:create";
            public const string Edit = "products:edit";
            public const string Delete = "products:delete";
        }

        public static class Customers
        {
            public const string View = "customers:view";
            public const string Create = "customers:create";
            public const string Edit = "customers:edit";
            public const string Delete = "customers:delete";
        }

        public static class Users
        {
            public const string View = "users:view";
            public const string Create = "users:create";
            public const string Edit = "users:edit";
            public const string Delete = "users:delete";
            public const string ManagePermissions = "users:manage_permissions";
        }

        public static class Transactions
        {
            public const string ViewAll = "transactions:view_all";
            public const string Create = "transactions:create";
        }

        public static class Sites
        {
            public const string View = "sites:view";
            public const string Create = "sites:create";
            public const string Edit = "sites:edit";
            public const string Delete = "sites:delete";
        }

        public static class Reports
        {
            public const string View = "reports:view";
        }
    }
}
