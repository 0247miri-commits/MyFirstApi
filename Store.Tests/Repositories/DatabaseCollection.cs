namespace Store.Tests.Repositories
{
    // כל מחלקות הבדיקה של הריפוזיטורי חולקות מסד אחד ולא רצות במקביל זו לזו
    [CollectionDefinition(Name)]
    public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
    {
        public const string Name = "Database";
    }
}
