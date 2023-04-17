using Bogus;
using Essentium3D.Hse240.Test.Attributes;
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
    public class GenericRepository_LastExecutedStatusTest : IDisposable
    {

        private readonly Realm _dbContext;
        private readonly Faker<LastExecutedStatus> _lastExecutedStatusFaker;
        public GenericRepository_LastExecutedStatusTest()
        {
            var config = new InMemoryConfiguration(Guid.NewGuid().ToString());
            _dbContext = Realm.GetInstance(config);

            _lastExecutedStatusFaker = new Faker<LastExecutedStatus>()
                                        .StrictMode(false)
                                        .RuleFor(o => o.LastStatus, f => f.Random.Number(15))
                                        .RuleFor(o => o.ExceutionTime, f => f.Date.RecentOffset());
        }
        public void Dispose()
        {
            _dbContext.Dispose();
        }

        [Fact]
        public void ShouldCreateTheRepository()
        {
            //Arrange 
            GenericRepository<LastExecutedStatus> repository;


            //Act 
            repository = new GenericRepository<LastExecutedStatus>(_dbContext);

            //Assert
            repository.Should().NotBeNull();

        }

        [Fact]
        public async Task ShouldAddElementAsync()
        {
            //Arrange 
            GenericRepository<LastExecutedStatus> repository = new GenericRepository<LastExecutedStatus>(_dbContext);
            var items = new LastExecutedStatus[] { _lastExecutedStatusFaker.Generate(), _lastExecutedStatusFaker.Generate(), _lastExecutedStatusFaker.Generate()};

            //Act 
            repository.Add(items[0]);



            //Assert
            var list = _dbContext.All<LastExecutedStatus>().ToList();
            var item = list.FirstOrDefault();

            list.Count.Should().Be(1); 
            item.Should().NotBeNull();
            item.Id.Should().Be(items[0].Id);
            item.LastStatus.Should().Be(items[0].LastStatus);
            item.ExceutionTime.Should().Be(items[0].ExceutionTime);
        }

        [Fact]
        public async Task ShouldAddAllElementAsync()
        {
            //Arrange 
            GenericRepository<LastExecutedStatus> repository = new GenericRepository<LastExecutedStatus>(_dbContext);
            var items = new LastExecutedStatus[] { _lastExecutedStatusFaker.Generate(), _lastExecutedStatusFaker.Generate(), _lastExecutedStatusFaker.Generate() };

            //Act 
             repository.Add(items);

            //Assert
            var list = _dbContext.All<LastExecutedStatus>().ToList();
          

            list.Count.Should().Be(3);
            int index = 0;
            list.ForEach(item =>
            {
                item.Should().NotBeNull();
                item.Id.Should().Be(items[index].Id);
                item.LastStatus.Should().Be(items[index].LastStatus);
                item.ExceutionTime.Should().Be(items[index].ExceutionTime);
                index++;
            });
        }


        [Fact]
        public async Task ShouldGetAllElementAsync()
        {
            //Arrange 
            GenericRepository<LastExecutedStatus> repository = new GenericRepository<LastExecutedStatus>(_dbContext);
            var items = new LastExecutedStatus[] { _lastExecutedStatusFaker.Generate(), _lastExecutedStatusFaker.Generate(), _lastExecutedStatusFaker.Generate() };

            _dbContext.Write(() =>
            {
                _dbContext.Add<LastExecutedStatus>(items);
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
                item.LastStatus.Should().Be(items[index].LastStatus);
                item.ExceutionTime.Should().Be(items[index].ExceutionTime);
                index++;
            });
        }


        [Fact]
        public async Task ShouldDeleteOneElementByItemAsync()
        {
            //Arrange 
            GenericRepository<LastExecutedStatus> repository = new GenericRepository<LastExecutedStatus>(_dbContext);
            var items = new LastExecutedStatus[] { _lastExecutedStatusFaker.Generate(), _lastExecutedStatusFaker.Generate(), _lastExecutedStatusFaker.Generate() };

            _dbContext.Write(() =>
            {
                _dbContext.Add<LastExecutedStatus>(items);
            });


            //Act 
             repository.Delete(items[1]);


            //Assert
            var list = _dbContext.All<LastExecutedStatus>().ToList();
            list.Count.Should().Be(2);
        }

        [Fact]
        public async Task ShouldDeleteOneElementByExpressionAsync()
        {
            //Arrange 
            GenericRepository<LastExecutedStatus> repository = new GenericRepository<LastExecutedStatus>(_dbContext);
            var items = new LastExecutedStatus[] { _lastExecutedStatusFaker.Generate(), _lastExecutedStatusFaker.Generate(), _lastExecutedStatusFaker.Generate() };

            _dbContext.Write(() =>
            {
                _dbContext.Add<LastExecutedStatus>(items);
            });
            var queryTerm = items[1].Id;

            //Act 
             repository.Delete(f=>f.Id == queryTerm);


            //Assert
            var list = _dbContext.All<LastExecutedStatus>().ToList();
            list.Count.Should().Be(2);
        }


        [Fact]
        public async Task ShouldDeleteAllElementsAsync()
        {
            //Arrange 
            GenericRepository<LastExecutedStatus> repository = new GenericRepository<LastExecutedStatus>(_dbContext);
            var items = new LastExecutedStatus[] { _lastExecutedStatusFaker.Generate(), _lastExecutedStatusFaker.Generate(), _lastExecutedStatusFaker.Generate() };

            _dbContext.Write(() =>
            {
                _dbContext.Add<LastExecutedStatus>(items);
            });

            //Act 
             repository.DeleteAll();


            //Assert
            var list = _dbContext.All<LastExecutedStatus>().ToList();
            list.Count.Should().Be(0);
        }


        [Fact]
        public async Task ShouldGetOneElementAsync()
        {
            //Arrange 
            GenericRepository<LastExecutedStatus> repository = new GenericRepository<LastExecutedStatus>(_dbContext);
            var items = new LastExecutedStatus[] { _lastExecutedStatusFaker.Generate(), _lastExecutedStatusFaker.Generate(), _lastExecutedStatusFaker.Generate() };

            _dbContext.Write(() =>
            {
                _dbContext.Add<LastExecutedStatus>(items);
            });
            var queryTerm = items[1].Id;

            //Act 
            var result =  repository.Single(f=>f.Id== queryTerm);


            //Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(items[1].Id);
            result.LastStatus.Should().Be(items[1].LastStatus);
            result.ExceutionTime.Should().Be(items[1].ExceutionTime);
        }

        [Fact]
        public async Task ShouldUpdateElementAsync()
        {
            //Arrange 
            GenericRepository<LastExecutedStatus> repository = new GenericRepository<LastExecutedStatus>(_dbContext);
            var items = new LastExecutedStatus[] { _lastExecutedStatusFaker.Generate(), _lastExecutedStatusFaker.Generate(), _lastExecutedStatusFaker.Generate() };

            _dbContext.Write(() =>
            {
                _dbContext.Add<LastExecutedStatus>(items);
            });
            var queryTerm = items[1].Id;


            var itemToUpdate = _dbContext.All<LastExecutedStatus>().Where(f => f.Id == queryTerm).FirstOrDefault();

            //Act 
            repository.Update( () => {
                itemToUpdate.LastStatus = GenericRepository_LastExecutedStatusConst.NEWSTATUS;

            });



            //Assert
            var itemToUpdated = _dbContext.All<LastExecutedStatus>().Where(f => f.Id == queryTerm).FirstOrDefault();
            itemToUpdated.Should().NotBeNull();
            itemToUpdated.LastStatus.Should().Be(GenericRepository_LastExecutedStatusConst.NEWSTATUS);
            
        }

    }
}
