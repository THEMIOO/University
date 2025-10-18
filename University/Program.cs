using University.Domain;
using University.Services;
using University.UI;

var teacher = new Teacher(id: "DOC-2025", fullName: "Francis Ramirez");
var service = new CourseService(teacher);

ConsoleMenu.Run(service);