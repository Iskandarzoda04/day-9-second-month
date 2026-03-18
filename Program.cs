using Domain.Entities;
using infrastucture.Servies;
//1
//var stService = new StudentService();
//
//var st1 = new Student
//{
// Firstname = "Salom",
// Lastname = "Salomzoda",
// Address = "R.Firdavsi",
// BirthDate = new DateTime(2000, 1, 1)
//};
//
//var st2 = new Student
//{
//Firstname = "Tabarzoda",
//Lastname = "Tesha",
//Address = "r.Rudaki",
//BirthDate = new DateTime(2000, 1, 1)
//};
//
//stService.Create(st1);
//stService.Create(st2);
//
//System.Console.WriteLine("====================================================");
//
//foreach (var item in stService.GetAll())
//{
//    Console.WriteLine($"{item.Id}\t{item.Firstname}\t{item.Address}");
//}
//
//System.Console.WriteLine("====================================================");
//
//var updatedStudent = new Student
//{
//    Id = 1,
//    Firstname = "Ali",
//    Lastname = "Valiev",
//    Address= "R.Somoni",
//    BirthDate = new DateTime(2000, 1, 1)
//};
//
//stService.Update(updatedStudent);
//
//System.Console.WriteLine("====================================================");
//
//foreach (var item in stService.GetAll())
//{
//    Console.WriteLine($"{item.Id}\t{item.Firstname}\t{item.Address}");
//}
//
//System.Console.WriteLine("====================================================");
//
//
//stService.Delete(1);
//
////System.Console.WriteLine("====================================================");
//
//foreach (var item in stService.GetAll())
//{
//    Console.WriteLine($"{item.Id}\t{item.Firstname}\t{item.Address}");
//}
//System.Console.WriteLine("====================================================");

//2
//var tchService = new TecherService();
//
//var tch1 = new Teacher
//{
//    Id = 1,
//    FirstName = "Salom",
//    LastName = "Salomzoda",
//    Position = "Muallim",
//    ExperienceAmount = 20,
//};
//
//var tch2 = new Teacher
//{
//    Id = 2,
//    FirstName = "Ali",
//    LastName = "Karimov",
//    Position = "Director",
//    ExperienceAmount = 15,
//};
//
//tchService.AddTeacher(tch1);
//tchService.AddTeacher(tch2);
//
//Console.WriteLine("====================================================");
//
//foreach (var item in tchService.GetTeacher())
//{
//    Console.WriteLine($"{item.Id}\t{item.FirstName}\t{item.LastName}\t{item.Position}");
//}
//
//Console.WriteLine("====================================================");
//
//Teacher teach1 = new Teacher()
//{
//    Id = 1,   
//    FirstName = "salom",
//    LastName = "salom",
//    Position = "Senior Teacher",
//    ExperienceAmount = 25,
//};
//
//tchService.UpdateTeacher(teach1);
//
//Console.WriteLine("====================================================");
//
//foreach (var item in tchService.GetTeacher())
//{
//    Console.WriteLine($"{item.Id}\t{item.FirstName}\t{item.LastName}\t{item.Position}");
//}
//
//Console.WriteLine("====================================================");
//
//tchService.DeleteTeacher(1);
//
//Console.WriteLine("====================================================");
//
//foreach (var item in tchService.GetTeacher())
//{
//    Console.WriteLine($"{item.Id}\t{item.FirstName}\t{item.LastName}\t{item.Position}");
//}
//
//Console.WriteLine("====================================================");
//

//task3
var postService = new PostService();

var post1 = new Post
{
    Title = "first post",
    Description = "This is first post",
    VoteAmount = 10,
    CreatedAt = DateTime.Now.AddYears(-2)
};

var post2 = new Post
{
    Title = "Second Post",
    Description = "This is second post",
    VoteAmount = 5,
    CreatedAt = DateTime.Now.AddYears(-3)
};

postService.AddPost(post1);
postService.AddPost(post2);

Console.WriteLine("====================================");

foreach (var item in postService.GetPost())
{
    Console.WriteLine($"{item.Id}\t{item.Title}\t{item.Description}\t{item.VoteAmount}");
}