using System.Data.Common;
using FixDesk.Application.Common.Interfaces;
using FixDesk.Infrastructure.Persistence;

namespace FixDesk.Infrastructure.Repositories.Queries.Bases
{
    // Base of every Dapper read repository.
    // The connection object is created closed and Dapper opens/closes it per command;
    // it is never opened in the constructor or held open across methods.
    public abstract class QueryRepository
    {
        protected readonly DbConnection Connection;

        // Session access for the read side: concrete repositories pull whatever they need
        // (user id, role, ...) from here instead of receiving it as a method parameter.
        protected readonly ICurrentUserContext CurrentUser;

        protected const string TableCustomers = "Customers";
        protected const string TableDevices = "Devices";
        protected const string TableBrands = "Brands";
        protected const string TableCategories = "Categories";
        protected const string TableUsers = "Users";
        protected const string TableTechnicians = "Technicians";
        protected const string TableShopSettings = "ShopSettings";
        protected const string TableRepairTickets = "RepairTickets";
        protected const string TableTicketQuotes = "TicketQuotes";
        protected const string TablePayments = "Payments";
        protected const string TableTicketNotes = "TicketNotes";
        protected const string TableTicketStatusHistory = "TicketStatusHistory";

        public Guid UserId
        {
            get
            {
                var userId = CurrentUser.UserId;
                if (userId == Guid.Empty)
                    throw new ArgumentNullException(nameof(userId), "UserId is not valid.");

                return userId;
            }
        }

        protected QueryRepository(ISqliteConnectionFactory connectionFactory, ICurrentUserContext currentUser)
        {
            Connection = connectionFactory.CreateConnection();
            CurrentUser = currentUser;
        }
    }
}
