using Microsoft.EntityFrameworkCore;
using Recepts.Controllers;
using Recepts.Data;
using Recepts.Data.Model;
using System;

namespace Recepts.Test
{

    public class Tests
    {

        private MyContext context;
        private UserController controller;

        [SetUp]
        public void Setup()
        {

            var options = new DbContextOptionsBuilder<MyContext>().UseInMemoryDatabase(databaseName: "RecipeDb").Options;

            context = new MyContext(options);
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            var user = new User
            {
                Id = 1,
                FirstName = "Dancho",
                LastName = "Georgiev",
                Age = 69,
                Username = "dan4o",
                Password = "danchoGeorgiev1234",
                Email = "dancho_2@gmail.com",

            };
            context.Users.Add(user);
            context.SaveChanges();

            controller = new UserController(context);



        }

        [TearDown]
        public void TearDown()
        {
            context.Dispose();
        }



        [Test]
        public void GetAllUsers()
        {
            var result = controller.GetAll();
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].FirstName, Is.EqualTo("Dancho"));
        }


        [Test]
        public void UpdateUsers()
        {
            var originalUser = new User()
            {
                Id = 2,
                FirstName = "Anna",
                LastName = "Petrova",
                Age = 34,
                Username = "Ann",
                Email = "anna@gmail.com",
                Password = "1234567890"
            };

            context.Users.Add(originalUser);
            context.SaveChanges();

            int AssignedId = originalUser.Id;

             var UpdatedUser = new User()
             {
                 Id = AssignedId,
                 FirstName = "Anna-Maria",
                 LastName = "Petrova",
                 Age = 43,
                 Username = "Anna-M",
                 Email = "anna-maria@gmail.com",
                 Password = "123456789"

             };

             

            

            controller.Update(UpdatedUser);

            var updated = context.Users.FirstOrDefault(u => u.Id == 3);

            Assert.That(updated.FirstName, Is.EqualTo("Anna-Maria"));
            Assert.That(updated.Age, Is.EqualTo("43"));
        }


        [Test]

        public void DeleteUsers()
        {
            controller.Delete(1);

            var deleted = context.Users.Find(1);
            Assert.That(deleted, Is.Null);
        }

        [Test]
        public void AddUser_AddsSuccessfully()
        {
            var newUser = new User
            {
                Id = 2,
                FirstName = "Anna",
                LastName = "Georgieva",
                Age = 34,
                Username = "Annnn",
                Email = "anna@gmail.com",
                Password = "12345678"
            };
            controller.Add(newUser);

            var added = context.Users.FirstOrDefault(u => u.FirstName == "Anna");
            Assert.That(added, Is.Not.Null);
            Assert.That(added.Age, Is.EqualTo(34));
        }

        

    }
}