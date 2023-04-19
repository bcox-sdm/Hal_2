using Bogus;
using Essentium3D.Hse240.Test.Attributes;
using Essentium3D.Storage.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Essentium3D.Storage.Repository;
using FluentAssertions;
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

        private readonly Realm _dbContext;
        private readonly Faker<MaintenanceModeTable> _MaintenanceModeFaker;
        public GenericRepository_MaintenanceModeTableTest()
        {
            var config = new InMemoryConfiguration(Guid.NewGuid().ToString());
            _dbContext = Realm.GetInstance(config);

            _MaintenanceModeFaker = new Faker<MaintenanceModeTable>()
                                        .StrictMode(false)
                                        .RuleFor(o => o.MaintenanceModeId, f => f.IndexVariable++)
                                        .RuleFor(o => o.PosX , f => f.Random.Number(300))
                                        .RuleFor(o => o.PosY , f => f.Random.Number(200))
                                        .RuleFor(o => o.PosZ , f => f.Random.Number(300));
        }
        public void Dispose()
        {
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
            repository.Add(items[0]);



            //Assert
            var list = _dbContext.All<MaintenanceModeTable>().ToList();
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
            var items = new MaintenanceModeTable[] { _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate() };

            //Act 
            repository.Add(items);

            //Assert
            var list = _dbContext.All<MaintenanceModeTable>().ToList();
          

            list.Count.Should().Be(3);
            int index = 0;
            list.ForEach(item =>
            {
                item.Should().NotBeNull();
                item.Id.Should().Be(items[index].Id);
                item.MaintenanceModeId.Should().Be(items[index].MaintenanceModeId);
                item.PosX.Should().Be(items[index].PosX);
                item.PosY.Should().Be(items[index].PosY);
                item.PosZ.Should().Be(items[index].PosZ);
                index++;
            });
        }


        [Fact]
        public async Task ShouldGetAllElementAsync()
        {
            //Arrange 
            GenericRepository<MaintenanceModeTable> repository = new GenericRepository<MaintenanceModeTable>(_dbContext);
            var items = new MaintenanceModeTable[] { _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate() };

            _dbContext.Write(() =>
            {
                _dbContext.Add<MaintenanceModeTable>(items);
            });


            //Act 
            var list  = repository.All().ToList();



            //Assert
            list.Count.Should().Be(3);
            int index = 0;
            list.ForEach(item =>
            {
                item.Should().NotBeNull();
                item.Id.Should().Be(items[index].Id);
                item.MaintenanceModeId.Should().Be(items[index].MaintenanceModeId);
                item.PosX.Should().Be(items[index].PosX);
                item.PosY.Should().Be(items[index].PosY);
                item.PosZ.Should().Be(items[index].PosZ);
                index++;
            });
        }


        [Fact]
        public async Task ShouldDeleteOneElementByItemAsync()
        {
            //Arrange 
            GenericRepository<MaintenanceModeTable> repository = new GenericRepository<MaintenanceModeTable>(_dbContext);
            var items = new MaintenanceModeTable[] { _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate() };

            _dbContext.Write(() =>
            {
                _dbContext.Add<MaintenanceModeTable>(items);
            });


            //Act 
            repository.Delete(items[1]);


            //Assert
            var list = _dbContext.All<MaintenanceModeTable>().ToList();
            list.Count.Should().Be(2);
        }

        [Fact]
        public async Task ShouldDeleteOneElementByExpressionAsync()
        {
            //Arrange 
            GenericRepository<MaintenanceModeTable> repository = new GenericRepository<MaintenanceModeTable>(_dbContext);
            var items = new MaintenanceModeTable[] { _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate() };

            _dbContext.Write(() =>
            {
                _dbContext.Add<MaintenanceModeTable>(items);
            });
            var queryTerm = items[1].Id;

            //Act 
            repository.Delete(f=>f.Id == queryTerm);


            //Assert
            var list = _dbContext.All<MaintenanceModeTable>().ToList();
            list.Count.Should().Be(2);
        }


        [Fact]
        public async Task ShouldDeleteAllElementsAsync()
        {
            //Arrange 
            GenericRepository<MaintenanceModeTable> repository = new GenericRepository<MaintenanceModeTable>(_dbContext);
            var items = new MaintenanceModeTable[] { _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate() };

            _dbContext.Write(() =>
            {
                _dbContext.Add<MaintenanceModeTable>(items);
            });

            //Act 
             repository.DeleteAll();


            //Assert
            var list = _dbContext.All<MaintenanceModeTable>().ToList();
            list.Count.Should().Be(0);
        }


        [Fact]
        public async Task ShouldGetOneElementAsync()
        {
            //Arrange 
            GenericRepository<MaintenanceModeTable> repository = new GenericRepository<MaintenanceModeTable>(_dbContext);
            var items = new MaintenanceModeTable[] { _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate(), _MaintenanceModeFaker.Generate() };

            _dbContext.Write(() =>
            {
                _dbContext.Add<MaintenanceModeTable>(items);
            });
            var queryTerm = items[1].Id;

            //Act 
            var result =  repository.Single(f=>f.Id== queryTerm);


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

            _dbContext.Write(() =>
            {
                _dbContext.Add<MaintenanceModeTable>(items);
            });
            var queryTerm = items[1].Id;


            var itemToUpdate = _dbContext.All<MaintenanceModeTable>().Where(f => f.Id == queryTerm).FirstOrDefault();

            //Act 
             repository.Update( () => {
                itemToUpdate.MaintenanceModeId = 100;

            });



            //Assert
            var itemToUpdated = _dbContext.All<MaintenanceModeTable>().Where(f => f.Id == queryTerm).FirstOrDefault();
            itemToUpdated.Should().NotBeNull();
            itemToUpdated.MaintenanceModeId.Should().Be(100);
            
        }

    }
}
