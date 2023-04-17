using Bogus;
using Essentium3D.Hse240.Test.Attributes;
using Essentium3D.Storage.Model;
using Essentium3D.Storage.Repository;
using FluentAssertions;
using Realms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Test.Storage
{
    [RealmDBCleanUpAttribute]
    public class GenericRepository_PreHeatRangesTest
    {
        private readonly Realm _dbContext;
        private readonly Faker<PreHeatRanges> _TableFaker;
        public GenericRepository_PreHeatRangesTest()
        {
            var config = new InMemoryConfiguration(Guid.NewGuid().ToString());
            _dbContext = Realm.GetInstance(config);

            _TableFaker = new Faker<PreHeatRanges>()
                                        .StrictMode(false)
                                        .RuleFor(o => o.MinTemperature, f => f.Random.Number(300))
                                        .RuleFor(o => o.MaxTemperature, f => f.Random.Number(200))
                                        .RuleFor(o => o.PreHeatTime, f => f.Random.Number(300))
                                        .RuleFor(o => o.OpenDoorMultiplier, f => f.Random.Number(300));
        }
        public void Dispose()
        {
            _dbContext.Dispose();
        }

        [Fact]
        public void ShouldCreateTheRepository()
        {
            //Arrange 
            GenericRepository<PreHeatRanges> repository;


            //Act 
            repository = new GenericRepository<PreHeatRanges>(_dbContext);

            //Assert
            repository.Should().NotBeNull();

        }

        [Fact]
        public async Task ShouldAddElementAsync()
        {
            //Arrange 
            GenericRepository<PreHeatRanges> repository = new GenericRepository<PreHeatRanges>(_dbContext);
            var items = new PreHeatRanges[] { _TableFaker.Generate(), _TableFaker.Generate(), _TableFaker.Generate() };

            //Act 
             repository.Add(items[0]);



            //Assert
            var list = _dbContext.All<PreHeatRanges>().ToList();
            var item = list.FirstOrDefault();
            item.Id.Should().Be(items[0].Id);
            item.MinTemperature.Should().Be(items[0].MinTemperature);
            item.MaxTemperature.Should().Be(items[0].MaxTemperature);
            item.OpenDoorMultiplier.Should().Be(items[0].OpenDoorMultiplier);
            item.PreHeatTime.Should().Be(items[0].PreHeatTime);
            list.Count.Should().Be(1);
        }

        [Fact]
        public async Task ShouldAddAllElementAsync()
        {
            //Arrange 
            GenericRepository<PreHeatRanges> repository = new GenericRepository<PreHeatRanges>(_dbContext);
            var items = new PreHeatRanges[] { _TableFaker.Generate(), _TableFaker.Generate(), _TableFaker.Generate() };

            //Act 
            repository.Add(items);

            //Assert
            var list = _dbContext.All<PreHeatRanges>().ToList();


            list.Count.Should().Be(3);
            int index = 0;
            list.ForEach(item =>
            {
                item.Should().NotBeNull();
                item.Id.Should().Be(items[index].Id);
                item.MinTemperature.Should().Be(items[index].MinTemperature);
                item.MaxTemperature.Should().Be(items[index].MaxTemperature);
                item.OpenDoorMultiplier.Should().Be(items[index].OpenDoorMultiplier);
                item.PreHeatTime.Should().Be(items[index].PreHeatTime);
                index++;
            });
        }


        [Fact]
        public async Task ShouldGetAllElementAsync()
        {
            //Arrange 
            GenericRepository<PreHeatRanges> repository = new GenericRepository<PreHeatRanges>(_dbContext);
            var items = new PreHeatRanges[] { _TableFaker.Generate(), _TableFaker.Generate(), _TableFaker.Generate() };

            _dbContext.Write(() =>
            {
                _dbContext.Add<PreHeatRanges>(items);
            });


            //Act 
            var list = repository.All().ToList();



            //Assert
            list.Count.Should().Be(3);
            int index = 0;
            list.ForEach(item =>
            {
                item.Should().NotBeNull();
                item.Id.Should().Be(items[index].Id);
                item.MinTemperature.Should().Be(items[index].MinTemperature);
                item.MaxTemperature.Should().Be(items[index].MaxTemperature);
                item.OpenDoorMultiplier.Should().Be(items[index].OpenDoorMultiplier);
                item.PreHeatTime.Should().Be(items[index].PreHeatTime);
                index++;
            });
        }


        [Fact]
        public async Task ShouldDeleteOneElementByItemAsync()
        {
            //Arrange 
            GenericRepository<PreHeatRanges> repository = new GenericRepository<PreHeatRanges>(_dbContext);
            var items = new PreHeatRanges[] { _TableFaker.Generate(), _TableFaker.Generate(), _TableFaker.Generate() };

            _dbContext.Write(() =>
            {
                _dbContext.Add<PreHeatRanges>(items);
            });


            //Act 
             repository.Delete(items[1]);


            //Assert
            var list = _dbContext.All<PreHeatRanges>().ToList();
            list.Count.Should().Be(2);
        }

        [Fact]
        public async Task ShouldDeleteOneElementByExpressionAsync()
        {
            //Arrange 
            GenericRepository<PreHeatRanges> repository = new GenericRepository<PreHeatRanges>(_dbContext);
            var items = new PreHeatRanges[] { _TableFaker.Generate(), _TableFaker.Generate(), _TableFaker.Generate() };

            _dbContext.Write(() =>
            {
                _dbContext.Add<PreHeatRanges>(items);
            });
            var queryTerm = items[1].Id;

            //Act 
            repository.Delete(f => f.Id == queryTerm);


            //Assert
            var list = _dbContext.All<PreHeatRanges>().ToList();
            list.Count.Should().Be(2);
        }


        [Fact]
        public async Task ShouldDeleteAllElementsAsync()
        {
            //Arrange 
            GenericRepository<PreHeatRanges> repository = new GenericRepository<PreHeatRanges>(_dbContext);
            var items = new PreHeatRanges[] { _TableFaker.Generate(), _TableFaker.Generate(), _TableFaker.Generate() };

            _dbContext.Write(() =>
            {
                _dbContext.Add<PreHeatRanges>(items);
            });

            //Act 
             repository.DeleteAll();


            //Assert
            var list = _dbContext.All<PreHeatRanges>().ToList();
            list.Count.Should().Be(0);
        }


        [Fact]
        public async Task ShouldGetOneElementAsync()
        {
            //Arrange 
            GenericRepository<PreHeatRanges> repository = new GenericRepository<PreHeatRanges>(_dbContext);
            var items = new PreHeatRanges[] { _TableFaker.Generate(), _TableFaker.Generate(), _TableFaker.Generate() };

            _dbContext.Write(() =>
            {
                _dbContext.Add<PreHeatRanges>(items);
            });
            var queryTerm = items[1].Id;

            //Act 
            var result =  repository.Single(f => f.Id == queryTerm);


            //Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(items[1].Id);
            result.MinTemperature.Should().Be(items[1].MinTemperature);
            result.MaxTemperature.Should().Be(items[1].MaxTemperature);
            result.OpenDoorMultiplier.Should().Be(items[1].OpenDoorMultiplier);
            result.PreHeatTime.Should().Be(items[1].PreHeatTime);
        }

        [Fact]
        public async Task ShouldUpdateElementAsync()
        {
            //Arrange 
            GenericRepository<PreHeatRanges> repository = new GenericRepository<PreHeatRanges>(_dbContext);
            var items = new PreHeatRanges[] { _TableFaker.Generate(), _TableFaker.Generate(), _TableFaker.Generate() };

            _dbContext.Write(() =>
            {
                _dbContext.Add<PreHeatRanges>(items);
            });
            var queryTerm = items[1].Id;


            var itemToUpdate = _dbContext.All<PreHeatRanges>().Where(f => f.Id == queryTerm).FirstOrDefault();

            //Act 
             repository.Update(() => {
                itemToUpdate.MinTemperature = 100;

            });



            //Assert
            var itemToUpdated = _dbContext.All<PreHeatRanges>().Where(f => f.Id == queryTerm).FirstOrDefault();
            itemToUpdated.Should().NotBeNull();
            itemToUpdated.MinTemperature.Should().Be(100);

        }
    }
}
