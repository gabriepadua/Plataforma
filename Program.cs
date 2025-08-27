using System;
using Balta.ContentContext;
using Balta.SubscriptionContext;

namespace Balta
{
    class Program
    {
        static void Main(string[] args)
        {
            var articles = new List<Article>();
            articles.Add(new Article("Article about OOP", "art-oop-1"));
            articles.Add(new Article("Article about .NET", "art-.Net-1"));
            articles.Add(new Article("Article about DDD", "art-DDD-1"));
            foreach (var article in articles)
            {
                Console.WriteLine(article.Id);
                Console.WriteLine(article.Title);
                Console.WriteLine(article.Url);
            }

            var courses = new List<Course>();
            var courseOOP = new Course("OOP Fundamentals", "oop-fundamentals");
            var courseCSHARP = new Course(".NET Fundamentals", ".NET-fundamentals");
            var courseDDD = new Course("DDD Fundamentals", "DDD-fundamentals");
            courses.Add(courseOOP);
            courses.Add(courseCSHARP);
            courses.Add(courseDDD);



            var careers = new List<Career>();
            var careerDotNet = new Career(".NET Specialist", ".NET-specialist");
            var careerItem2 = new CareerItem(2, ".NET Fundamentals 1", "", null);
            var careerItem3 = new CareerItem(3, "Learn DDD", "", courseCSHARP);
            var careerItem = new CareerItem(1, "OOP .NET", "", courseDDD);
            careerDotNet.Items.Add(careerItem2);
            careerDotNet.Items.Add(careerItem3);
            careerDotNet.Items.Add(careerItem);
            careers.Add(careerDotNet);

            foreach (var career in careers)
            {
                Console.WriteLine(career.Title);
                foreach (var item in career.Items.OrderBy(x => x.Order))
                {
                    Console.WriteLine($"{item.Order} - {item.Title}");
                    Console.WriteLine(item.Course?.Title);
                    Console.WriteLine(item.Course?.Level);

                    foreach (var notification in item.Notifications)
                    {
                        Console.WriteLine($"{notification.Property} - {notification.Message}");
                    }
                }

                var payPalSubscription = new PayPalSubscription();
                var student = new Student();

                student.CreateSubscription(payPalSubscription);

            }
        }
    }
}