using Bogus;
using Essentium3D.Hse240.Test.Attributes;
using Essentium3D.Storage.Context;
using Essentium3D.Storage.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Essentium3D.Storage.Repository;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Realms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Essentium3D.Hse240.Test.Storage
{
    [RealmDBCleanUpAttribute]
    public class GenericRepository_MaintenanceModeTableTest : IDisposable
    {

        private readonly PrinterDBContext _dbContext;
        private readonly Faker<MaintenanceModeTable> _MaintenanceModeFaker;

        private string connectionString = $"DataSource={new Guid().ToString()};mode=memory;cache=shared";
        private SqliteConnection keepAliveConnection;


        public GenericRepository_MaintenanceModeTableTest()
        {
            keepAliveConnection = new SqliteConnection(connectionString);
            keepAliveConnection.Open();


            _dbContext = new PrinterDBContext(connectionString);
            _dbContext.Database.EnsureCreated();

            _MaintenanceModeFaker = new Faker<MaintenanceModeTable>()
                                        .StrictMode(false)
                                        .RuleFor(o => o.MaintenanceModeId, f =>15+ f.IndexVariable++)
                                        .RuleFor(o => o.PosX , f => f.Random.Number(300))
                                        .RuleFor(o => o.PosY , f => f.Random.Number(200))
                                        .RuleFor(o => o.PosZ , f => f.Random.Number(300));
        }
        public void Dispose()
        {
            keepAliveConnection.Close();
            keepAliveConnection.Dispose();
            _dbContext.Dispose();
        }

        [Fact]
        public void ShouldCreateTheRepository()
        {
            //Arrange 
            GenericRepository<MaintenanceModeTable> repository;


            //Act 
            repository = new GenericRepository<MaintenanceModeTable>(_dbContext);

            //Assert
            repository.Should().NotBeNull();

        }

        [Fact]
        public async Task ShouldAddElementAsync()
        {
            //Arrange 
            GenericRepository<MaintenanceModeTable> repository = new GenericRepository<MaintenanceModeTable>(_dbContext);
            var items = new MaintenanceModeTable[] { _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate()};

            //Act 
            await repository.Add(items[0]);



            //Assert
            var list = _dbContext.MaintenanceModeTables.Where(D=>D.MaintenanceModeId== items[0].MaintenanceModeId).ToList();
            var item = list.FirstOrDefault();
            item.Id.Should().Be(items[0].Id);
            item.MaintenanceModeId.Should().Be(items[0].MaintenanceModeId);
            item.PosX.Should().Be(items[0].PosX);
            item.PosY.Should().Be(items[0].PosY);
            item.PosZ.Should().Be(items[0].PosZ);
            list.Count.Should().Be(1); 
        }

        [Fact]
        public async Task ShouldAddAllElementAsync()
        {
            //Arrange 
            GenericRepository<MaintenanceModeTable> repository = new GenericRepository<MaintenanceModeTable>(_dbContext);
            var items = new MaintenanceModeTable[] { _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate() }.OrderBy(D=>D.MaintenanceModeId).ToList();
            var expected = _dbContext.MaintenanceModeTables.Count() + 3;
            var expecteditems = _dbContext.MaintenanceModeTables.ToList().Union(items).OrderBy(D => D.MaintenanceModeId).ToList();
            //Act 
            await repository.Add(items);

            //Assert
            var list = _dbContext.MaintenanceModeTables.OrderBy(D => D.MaintenanceModeId).ToList();
          

            list.Count.Should().Be(expected);
            int index = 0;
            list.Should().Equal(expecteditems);
            
        }


        [Fact]
        public async Task ShouldGetAllElementAsync()
        {
            //Arrange 
            GenericRepository<MaintenanceModeTable> repository = new GenericRepository<MaintenanceModeTable>(_dbContext);
            var items = new MaintenanceModeTable[] { _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate() };
            var expected = _dbContext.MaintenanceModeTables.Count() + 3;
            var expecteditems = _dbContext.MaintenanceModeTables.ToList().Union(items).OrderBy(D => D.MaintenanceModeId).ToList();
            await  _dbContext.AddRangeAsync(items);
            await _dbContext.SaveChangesAsync();
            //Act 
            var list  = repository.All().OrderBy(D => D.MaintenanceModeId).ToList();



            //Assert
            list.Count.Should().Be(expected);
            int index = 0;
            list.Should().Equal(expecteditems);
        }


        [Fact]
        public async Task ShouldDeleteOneElementByItemAsync()
        {
            //Arrange 
            GenericRepository<MaintenanceModeTable> repository = new GenericRepository<MaintenanceModeTable>(_dbContext);
            var items = new MaintenanceModeTable[] { _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate() };
            await _dbContext.AddRangeAsync(items);
            await _dbContext.SaveChangesAsync();
            var expected = _dbContext.MaintenanceModeTables.Count() - 1;
            //Act 
            repository.Delete(items[1]);


            //Assert
            var list = _dbContext.MaintenanceModeTables.ToList();
            list.Count.Should().Be(expected);
        }

        [Fact]
        public async Task ShouldDeleteOneElementByExpressionAsync()
        {
            //Arrange 
            GenericRepository<MaintenanceModeTable> repository = new GenericRepository<MaintenanceModeTable>(_dbContext);
            var items = new MaintenanceModeTable[] { _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate() };
           
           
            await _dbContext.AddRangeAsync(items);
            await _dbContext.SaveChangesAsync();

            var expected = _dbContext.MaintenanceModeTables.Count() - 1;

            var queryTerm = items[1].Id;

            //Act 
            repository.Delete(f=>f.Id == queryTerm);


            //Assert
            var list = _dbContext.MaintenanceModeTables.ToList();
            list.Count.Should().Be(expected);
        }


        [Fact]
        public async Task ShouldDeleteAllElementsAsync()
        {
            //Arrange 
            GenericRepository<MaintenanceModeTable> repository = new GenericRepository<MaintenanceModeTable>(_dbContext);
            var items = new MaintenanceModeTable[] { _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate() };

            await    _dbContext.AddRangeAsync(items);
            await _dbContext.SaveChangesAsync();

            //Act 
             await repository.DeleteAll();


            //Assert
            var list = _dbContext.MaintenanceModeTables.ToList();
            list.Count.Should().Be(0);
        }


        [Fact]
        public async Task ShouldGetOneElementAsync()
        {
            //Arrange 
            GenericRepository<MaintenanceModeTable> repository = new GenericRepository<MaintenanceModeTable>(_dbContext);
            var items = new MaintenanceModeTable[] { _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate() };

             await   _dbContext.AddRangeAsync(items);
            await _dbContext.SaveChangesAsync();

            var queryTerm = items[1].Id;

            //Act 
            var result = await repository.Single(f=>f.Id== queryTerm);


            //Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(items[1].Id);
            result.MaintenanceModeId.Should().Be(items[1].MaintenanceModeId);
            result.PosX.Should().Be(items[1].PosX);
            result.PosY.Should().Be(items[1].PosY);
            result.PosZ.Should().Be(items[1].PosZ);
        }

        [Fact]
        public async Task ShouldUpdateElementAsync()
        {
            //Arrange 
            GenericRepository<MaintenanceModeTable> repository = new GenericRepository<MaintenanceModeTable>(_dbContext);
            var items = new MaintenanceModeTable[] { _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate() };

             await   _dbContext.AddRangeAsync(items);
            await _dbContext.SaveChangesAsync();
            var queryTerm = items[1].Id;


            var itemToUpdate = _dbContext.MaintenanceModeTables.Where(f => f.Id == queryTerm).FirstOrDefault();

            //Act 
            itemToUpdate.MaintenanceModeId = 100;
            repository.Update(itemToUpdate);



            //Assert
            var itemToUpdated = _dbContext.MaintenanceModeTables.Where(f => f.Id == queryTerm).FirstOrDefault();
            itemToUpdated.Should().NotBeNull();
            itemToUpdated.MaintenanceModeId.Should().Be(100);
            
        }

    }
}
