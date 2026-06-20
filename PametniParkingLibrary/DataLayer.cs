using System;
using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using NHibernate;
using PametniParking.Mapiranja;

namespace PametniParking
{
    public class DataLayer
    {
        private static ISessionFactory _factory;
        private static readonly object LockObject = new object();

        public static ISession GetSession()
        {
            if (_factory == null)
            {
                lock (LockObject)
                {
                    _factory ??= CreateSessionFactory();
                }
            }

            return _factory.OpenSession();
        }

        private static ISessionFactory CreateSessionFactory()
        {
            var cfg = OracleManagedDataClientConfiguration.Oracle10
                .ShowSql()
                .ConnectionString(c =>
                    c.Is("Data Source=gislab-oracle.elfak.ni.ac.rs:1521/SBP_PDB;User Id=S19570;Password=S19570"));

            return Fluently.Configure()
                .Database(cfg)
                .ExposeConfiguration(c => c.SetProperty(NHibernate.Cfg.Environment.Dialect, typeof(NHibernate.Dialect.Oracle12cDialect).AssemblyQualifiedName))
                .Mappings(m => m.FluentMappings.AddFromAssemblyOf<ZonaMapiranja>())
                .BuildSessionFactory();
        }
    }
}
