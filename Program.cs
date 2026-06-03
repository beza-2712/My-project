using System.Diagnostics;//For sesion 3

string? region = null;

String? upperRegion = region?.ToUpper();
Console.WriteLine($"Region(conditional):{upperRegion}");


string displayRegion = region ??"Unassigned";
Console.WriteLine($"Region(coalesced):{displayRegion}");


region ??="addis ababa";
Console.WriteLine($"Region(assigned):region");


string studentName="Abeba";
string studentId="stu-001";
int enrollmentCount=3;
decimal grantAmount=1999.99m;
DateTime enrolledAt=DateTime.UtcNow;
string? campusRegion=null;

Console.WriteLine($"Student:{studentName}({studentId})");
Console.WriteLine($"courses:{enrollmentCount}");
Console.WriteLine($"Grant:{grantAmount}");
Console.WriteLine($"Enrolled:{enrolledAt:yyyy-MM-dd}");
Console.WriteLine($"Campus:{campusRegion ??"Not assigned"}");



//EXERCIES 2


double grantperStudent=1999.99;
double totalAllocation = grantperStudent*100_000;
Console.WriteLine($"Total allocated(double):{totalAllocation}");


decimal grantPerStudent=1999.99m;
decimal totalallocation = grantPerStudent*100_000m;

Console.WriteLine($"Total allocated (decimal): {totalallocation}");
Console.WriteLine($"Total allocated (formatted): {totalallocation:F2}"); 

//EXERCISE 3

var enrollment = new EnrollmentRecord("stu-001","cs-401",DateTime.UtcNow);
Console.WriteLine(enrollment);

var corrected = enrollment with {Coursecode="cs-402"};
Console.WriteLine(corrected);

var duplicate = new EnrollmentRecord("stu-001","cs-401",enrollment.EnrolledAt);
Console.WriteLine($"Same data?{enrollment==duplicate}");

//part 2
var course = new Course{Code ="cs-401", Title= "Advance",Capacity=30};
Console.WriteLine($"Code:{course.Code},Course:{course.Title} Capacity:{course.Capacity}");

try{
    course.Capacity=-5;
}
catch(ArgumentOutOfRangeException ex){
    Console.WriteLine($"caught:{ex.Message}");
}

try{
    course.Title="";
}
catch(ArgumentException ex){
 Console.WriteLine($"caught:{ex.Message}");
}


//Exercise part 3
var s =new Student{Id ="S1",Name="abebe",Age=20,GPA=3.75m};
Console.WriteLine($"id={s.Id},name={s.Name},Age={s.Age},GPA={s.GPA}");

//Exercise 3B
void PrintGradeReport(IEnumerable<IGradable>assessments){
    Console.WriteLine("--Grade Report----");
    foreach(var item in assessments){
        Console.WriteLine($"{item.Title}:{item.CalculateGrade():F2}%");
    }
}

IGradable[] cohortAssessments=[
    new Quiz {Title="C# Basics",CorrectAnswer=18,TotalQuestion=20},
    new LabAssignment {Title="Registration API",FunctionalityScore=90m,CodeQualityScore=85m}
];

PrintGradeReport(cohortAssessments);

//Session 2

var service = new EnrollmentService();

var validStudent = new Student{Id = "s1", Name = "Abebe",Age=20,GPA=3.8m};
var validCourse = new Course{Code ="cs-401",Title="Advanced C#",Capacity=30};
var result=service.ProcessRegistration(validStudent,validCourse);
Console.WriteLine($"Enrolled:{validStudent.Id}in{validCourse.Code}");
new EnrollmentRecord(validStudent.Id,validCourse.Code, DateTime.UtcNow);

try{
    service.ProcessRegistration(null,validCourse);
    }
    catch(ArgumentNullException ex){
        Console.WriteLine($"Guard caught:{ex.ParamName}");
    }
    var fullCourse = new Course{Code="cs-402",Title="Full course",Capacity=1};
    fullCourse.EnrolledCount=1;
    try{
        service.ProcessRegistration(validStudent,fullCourse);
    }
    catch(InvalidOperationException ex){
        Console.WriteLine($"Business rule:{ex.Message}");
    }


//Exercise 5


List<Student> students=[
new Student { Id = "S0", Name = "Äbebe", Age = 22,GPA = 2.8m},
new Student { Id = "S1", Name = "Saron", Age = 22, GPA = 3.8m },
new Student { Id = "S2", Name = "Kidane", Age = 21, GPA = 2.4m },
new Student { Id = "S3", Name = "Dawit", Age = 20, GPA = 3.1m },
new Student { Id = "S4", Name = "Sara", Age = 23, GPA = 3.9m },
new Student { Id = "S5", Name = "Frehiwot", Age = 19, GPA = 2.0m },
new Student { Id = "S6", Name = "Yonas", Age = 24, GPA = 3.5m },
new Student { Id = "S7", Name = "Meron", Age = 22, GPA = 1.8m },
new Student { Id = "S8", Name = "Tesfaye", Age = 21, GPA = 2.9m },
];
//Step 2
var leaderboard= students
    .Where(s => s.GPA >= 3.5m) 
    .OrderByDescending(s => s.GPA)
    .Select(s => s.Name) 
    .ToList();

foreach (var name in leaderboard)
{
    Console.WriteLine($"Found {name} Honor Students");
}

//Step 3
decimal averageGpa =students.Average(s=>s.GPA);
Console.WriteLine($"\nClass Average GPA: {averageGpa:F2}");

//Step 4
var groups = students.GroupBy(s => s.GPA switch
{
    >= 3.5m => "Honors",
    >= 2.5m => "Good Standing",
    _       => "Academic Warning" 
});
Console.WriteLine("\n--- Academic Standing Report ---");

foreach (var group in groups)
{
    Console.WriteLine($"\n{group.Key} ({group.Count()}):");
    
    foreach (var student in group)
    {
        Console.WriteLine($" {student.Name} GPA: {student.GPA}");
    }
}

//Step 5
string [] backendCourses=["C#,ASP.NET Core"];
string [] frontendCourse=["TypeScript,Angular"];
string [] allCourses =[..backendCourses,..frontendCourse];
Console.WriteLine($"\nFull curricuum:{string.Join(",",allCourses)}");

//Session 3 Exercise 6


// it will Block 
var sw = Stopwatch.StartNew();
for (int i=0; i<5;i++){
    Thread.Sleep(300);
}
Console.WriteLine($"Blocking sequential:{sw.ElapsedMilliseconds}ms");
// Async but sequential
sw.Restart();
for(int i=0; i<5;i++){
    await Task.Delay(300);
}
Console.WriteLine($"Async sequentail:{ sw.ElapsedMilliseconds}ms");
//Async but parallel
sw.Restart();
var tasks = Enumerable.Range(0,5).Select(_=> Task.Delay(300));
await Task.WhenAll(tasks);
Console.WriteLine($"Async parallel:{sw.ElapsedMilliseconds}");

//step 2
async Task<Student> FetchStudentAsync(string id){
    Console.WriteLine($"Fetchcing {id} ");
    await Task.Delay(300);
    return new Student{
        Id=id,
        Name=$"Student-{id}",
        Age= 20,
        GPA = id switch{
            "S1" =>3.8m,
            "S2" =>2.4m,
            "S3" =>3.5m,
            "S4" =>1.9m,
            _=>2.5m
        }
    };
}

async Task <Course>FetchCourseAsync(string code){
    Console.WriteLine($"Fetching Course{code} ");
    await Task.Delay(200);
    return new Course{
        Code=code,
        Title=$"Course-{code}",
        Capacity = code switch{
            "CRS-101"=>2,
            "CRS-201"=>30,
            "CRS-301"=>15,
            _=> 25
        }
    };
}

//step 3
// Load in Parallel
sw.Restart();
string[] studentIds = ["S1", "S2", "S3", "S4", "S5"];
string[] courseCodes = ["CRS-101", "CRS-201", "CRS-301"];

var studentTasks = studentIds.Select(id => FetchStudentAsync(id));
var courseTasks = courseCodes.Select(code => FetchCourseAsync(code));

// Both arrays load concurrently
Student[] students1 = await Task.WhenAll(studentTasks);
Course[] courses = await Task.WhenAll(courseTasks);

Console.WriteLine($"\nLoaded {students1.Length} students and {courses.Length} courses in {sw.ElapsedMilliseconds}ms");

// FIX A: Cleaned up variable names
foreach (var student1 in students1)
{
    Console.WriteLine($" {student1.Name} GPA: {student1.GPA}");
}

// Load students in parallel, then attempt to enroll each one
var enrollCourse = new Course { Code = "CRS-101", Title = "C# Mastery", Capacity = 2 };
var enrollService = new EnrollmentService();
var enrollments = new List<EnrollmentRecord>();
var failures = new List<string>();

sw.Restart();
// FIX B: Loops through students1
foreach (var student in students1)
{
    try
    {
        var record = enrollService.ProcessRegistration(student, enrollCourse);
        enrollCourse.EnrolledCount++;
        enrollments.Add(record);
        Console.WriteLine($" Enrolled: {student.Name}");
    }
    catch (InvalidOperationException ex)
    {
        failures.Add($"{student.Name}: {ex.Message}");
        Console.WriteLine($" Rejected: {student.Name} {ex.Message}");
    }
}

try
{
    // FIX: Set Capacity = 1 and EnrolledCount = 1 to satisfy Model constraints while still triggering overflow
    var overflowCourse = new Course { Code = "CRS-999", Title = "Overflow Test", Capacity = 1, EnrolledCount = 1 };
    enrollService.ProcessRegistration(new Student { Id = "S99", Name = "Test", Age = 20, GPA = 3.0m }, overflowCourse);
}
catch (CapacityReachedException ex)
{
    Console.WriteLine($"\nDomain exception caught:");
    Console.WriteLine($" Course: {ex.CourseCode}");
    Console.WriteLine($" Message: {ex.Message}");
}

// Stop the timer
sw.Stop();

// FIX C: Calculates average using students1
decimal classAverage = students1.Length > 0
    ? students1.Average(s => s.GPA)
    : 0m;

// Print the final report
Console.WriteLine("\n========== ENROLLMENT SUMMARY ==========");
Console.WriteLine($"Total students loaded: {students1.Length}");
Console.WriteLine($"Successful enrollments: {enrollments.Count}");
Console.WriteLine($"Failed enrollments: {failures.Count}");
Console.WriteLine($"Class average GPA: {classAverage:F2}");
Console.WriteLine($"Total elapsed time: {sw.ElapsedMilliseconds}ms");

if (failures.Count > 0)
{
    Console.WriteLine("\n--- Failure Details ---");
    foreach (var failure in failures)
    {
        Console.WriteLine($" {failure}");
    }
}
Console.WriteLine("========================================");