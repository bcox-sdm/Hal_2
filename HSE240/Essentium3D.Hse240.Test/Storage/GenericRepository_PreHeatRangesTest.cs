using Bogus;
using Essentium3D.Hse240.Test.Attributes;
using Essentium3D.Storage.Context;
using Essentium3D.Storage.Model;
using Essentium3D.Storage.Repository;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Realms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Test.Storage
{
    [RealmDBCleanUpAttribute]
    public class GenericRepository_PreHeatRangesTest : IDisposable
    {
        private readonly PrinterDBContext _dbContext;
        private readonly Faker<PreHeatRanges> _TableFaker;

        
        private SqliteConnection keepAliveConnection;

        public GenericRepository_PreHeatRangesTest()
        {
            string connectionString = $"DataSource={new Guid().ToString()+DateTime.Now.Ticks};mode=memory;cache=shared";
            keepAliveConnection = new SqliteConnection(connectionString);
            keepAliveConnection.Open();


            _dbContext = new PrinterDBContext(connectionString);
            _dbContext.Database.EnsureDeleted();
            _dbContext.Database.EnsureCreated();

            _TableFaker = new Faker<PreHeatRanges>()
                                        .StrictMode(false)
                                        .RuleFor(o => o.MinTemperature, f => f.Random.Number(300))
                                        .RuleFor(o => o.MaxTemperature, f => f.Random.Number(200))
                                        .RuleFor(o => o.PreHeatTime, f => f.Random.Number(300))
                                        .RuleFor(o => o.OpenDoorMultiplier, f => f.Random.Number(300));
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
            await repository.Add(items[0]);



            //Assert
            var list = _dbContext.PreHeatRanges.Where(D => D.Id == items[0].Id).ToList();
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
            var expected = _dbContext.PreHeatRanges.Count() + 3;
            var expecteditems = _dbContext.PreHeatRanges.ToList().Union(items).OrderBy(D => D.MinTemperature).ToList();
            
            //Act 
            await repository.Add(items);

            //Assert
            var list = _dbContext.PreHeatRanges.ToList().OrderBy(D => D.MinTemperature).ToList();


            list.Count.Should().Be(expected);
            int index = 0;
            list.Should().Equal(expecteditems);
            //list.ForEach(item =>
            //{
            //    item.Should().NotBeNull();
            //    item.Id.Should().Be(items[index].Id);
            //    item.MinTemperature.Should().Be(items[index].MinTemperature);
            //    item.MaxTemperature.Should().Be(items[index].MaxTemperature);
            //    item.OpenDoorMultiplier.Should().Be(items[index].OpenDoorMultiplier);
            //    item.PreHeatTime.Should().Be(items[index].PreHeatTime);
            //    index++;
            //});
        }


        [Fact]
        public async Task ShouldGetAllElementAsync()
        {
            //Arrange 
            GenericRepository<PreHeatRanges> repository = new GenericRepository<PreHeatRanges>(_dbContext);
            var items = new PreHeatRanges[] { _TableFaker.Generate(), _TableFaker.Generate(), _TableFaker.Generate() };
            var expected = _dbContext.PreHeatRanges.Count() + 3;
            var expecteditems = _dbContext.PreHeatRanges.ToList().Union(items).OrderBy(D => D.MinTemperature).ToList();
            _dbContext.AddRange(items);
            await _dbContext.SaveChangesAsync();

            //Act 
            var list = repository.All().ToList().OrderBy(D => D.MinTemperature).ToList();



            //Assert
            list.Count.Should().Be(expected);
            int index = 0;
            list.Should().Equal(expecteditems);
        }


        [Fact]
        public async Task ShouldDeleteOneElementByItemAsync()
        {
            //Arrange 
            GenericRepository<PreHeatRanges> repository = new GenericRepository<PreHeatRanges>(_dbContext);
            var items = new PreHeatRanges[] { _TableFaker.Generate(), _TableFaker.Generate(), _TableFaker.Generate() };

            await _dbContext.AddRangeAsync(items);
            await _dbContext.SaveChangesAsync();
            var expected = _dbContext.PreHeatRanges.Count() - 1;

            //Act 
            repository.Delete(items[1]);


            //Assert
            var list = _dbContext.PreHeatRanges.ToList();
            list.Count.Should().Be(expected);
        }

        [Fact]
        public async Task ShouldDeleteOneElementByExpressionAsync()
        {
            //Arrange 
            GenericRepository<PreHeatRanges> repository = new GenericRepository<PreHeatRanges>(_dbContext);
            var items = new PreHeatRanges[] { _TableFaker.Generate(), _TableFaker.Generate(), _TableFaker.Generate() };

            await _dbContext.AddRangeAsync(items);
            await _dbContext.SaveChangesAsync();

            var expected = _dbContext.PreHeatRanges.Count() - 1;
            var queryTerm = items[1].Id;

            //Act 
            await repository.Delete(f => f.Id == queryTerm);


            //Assert
            var list = _dbContext.PreHeatRanges.ToList();
            list.Count.Should().Be(expected);
        }


        [Fact]
        public async Task ShouldDeleteAllElementsAsync()
        {
            //Arrange 
            GenericRepository<PreHeatRanges> repository = new GenericRepository<PreHeatRanges>(_dbContext);
            var items = new PreHeatRanges[] { _TableFaker.Generate(), _TableFaker.Generate(), _TableFaker.Generate() };

            await _dbContext.AddRangeAsync(items);
            await _dbContext.SaveChangesAsync();

            //Act 
            await repository.DeleteAll();


            //Assert
            var list = _dbContext.PreHeatRanges.ToList();
            list.Count.Should().Be(0);
        }


        [Fact]
        public async Task ShouldGetOneElementAsync()
        {
            //Arrange 
            GenericRepository<PreHeatRanges> repository = new GenericRepository<PreHeatRanges>(_dbContext);
            var items = new PreHeatRanges[] { _TableFaker.Generate(), _TableFaker.Generate(), _TableFaker.Generate() };

            await _dbContext.AddRangeAsync(items);
            await _dbContext.SaveChangesAsync();
            var queryTerm = items[1].Id;

            //Act 
            var result = await repository.Single(f => f.Id == queryTerm);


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

             await   _dbContext.AddRangeAsync(items);
            await _dbContext.SaveChangesAsync();
            var queryTerm = items[1].Id;


            var itemToUpdate = _dbContext.PreHeatRanges.Where(f => f.Id == queryTerm).FirstOrDefault();

            //Act 
            itemToUpdate.MinTemperature = 100;
            await repository.Update(itemToUpdate);




            //Assert
            var itemToUpdated = _dbContext.PreHeatRanges.Where(f => f.Id == queryTerm).FirstOrDefault();
            itemToUpdated.Should().NotBeNull();
            itemToUpdated.MinTemperature.Should().Be(100);

        }
    }
}
