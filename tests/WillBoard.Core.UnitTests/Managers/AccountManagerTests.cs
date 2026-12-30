using WillBoard.Core.Entities;
using WillBoard.Core.Enums;
using WillBoard.Core.Managers;
using Xunit;

namespace WillBoard.Core.UnitTests.Managers
{
    public class AccountManagerTests
    {
        private const string BoardId = "a";

        [Fact]
        public void CheckPermission_NoAccount_ReturnsFalse()
        {
            var accountManager = new AccountManager();
            accountManager.SetAuthorizationCollection(new Authorization[] { CreateAuthorization(BoardId, true) });

            AssertPermission(accountManager, false, false);
        }

        [Fact]
        public void CheckPermission_AdministratorWithoutAuthorization_ReturnsTrue()
        {
            var accountManager = CreateAccountManager(AccountType.Administrator);

            AssertPermission(accountManager, true, true);
        }

        [Fact]
        public void CheckPermission_NoAuthorizationCollection_ReturnsFalse()
        {
            var accountManager = CreateAccountManager(AccountType.User);

            AssertPermission(accountManager, false, false);
        }

        [Fact]
        public void CheckPermission_AuthorizationOfAnotherBoard_ReturnsFalse()
        {
            var accountManager = CreateAccountManager(AccountType.User, CreateAuthorization("b", true));

            AssertPermission(accountManager, false, false);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void CheckPermission_AuthorizationOfBoard_UsesSelector(bool permissionBanCreate)
        {
            var accountManager = CreateAccountManager(
                AccountType.User,
                CreateAuthorization("b", permissionBanCreate == false),
                CreateAuthorization(BoardId, permissionBanCreate));

            AssertPermission(accountManager, true, permissionBanCreate);
        }

        private static void AssertPermission(AccountManager accountManager, bool expectedBoard, bool expectedPermission)
        {
            Assert.Equal(expectedBoard, accountManager.CheckPermission(BoardId));
            Assert.Equal(expectedPermission, accountManager.CheckPermission(BoardId, a => a.PermissionBanCreate));
        }

        private static AccountManager CreateAccountManager(AccountType accountType, params Authorization[] authorizationArray)
        {
            var accountManager = new AccountManager();
            accountManager.SetAccount(new Account() { Type = accountType });

            if (authorizationArray.Length > 0)
            {
                accountManager.SetAuthorizationCollection(authorizationArray);
            }

            return accountManager;
        }

        private static Authorization CreateAuthorization(string boardId, bool permissionBanCreate)
        {
            return new Authorization()
            {
                BoardId = boardId,
                PermissionBanCreate = permissionBanCreate
            };
        }
    }
}
