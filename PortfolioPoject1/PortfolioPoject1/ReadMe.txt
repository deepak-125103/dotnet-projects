1. Program.cs 
	(Most importent file)=> Brain of the Project.
	-> Ye project ka entry point hai jahan se application start hota hai.
	-> Ye Server configer karta hai or MVC ,API ,Authentication jese services ko setup karta hai.
		Request pipeline ko set krta hai(Middleware)

		=> Isme sbse phle builder bnta hai jisme services add krte hai of fir 
			app bnta hai jisme middleware or endpoints configure krte hai.

		var builder = WebApplication.CreateBuilder(args);

		// Services add
		builder.Services.AddControllersWithViews();

		var app = builder.Build();

		// Middleware
		app.UseRouting();
		app.UseAuthorization();

		app.MapDefaultControllerRoute();
		app.Run();

2. appsettings.json => Configuration file hai jisme application ki settings or configurations store hoti hai.
	-> Jaise database connection strings,API keys,custom settings waghera.
	-> Production me sensitive info yahin hota hai.

	{
		"ConnectionStrings": {
		"Default": "Server=.;Database=MyDb;Trusted_Connection=True;"
		}
	}


3. Properties/launchSettings.json => Ye file application ke launch settings ko define krti hai.
	-> Jaise ki different environments ke liye URLs,profiles waghera.
	-> Project kis Url & port pr chalega ye yahin set krte hai.

	"applicationUrl": "https://localhost:7200;http://localhost:5200"


4. Controllers Folder => Ye folder application ke controllers ko contain krta hai.
	-> Controllers user requests ko handle krte hai or appropriate responses return krte hai.
	-> Ye Models or Views ke beech mediator ka kaam krte hai.

		Example: HomeController.cs
		public class HomeController : Controller
		{
			public IActionResult Index()
			{
				return View();
			}
		}

	📌 Browser se request → Controller → View


5. Models Folder => Ye folder application ke data models ko contain krta hai.
	-> Models application ke data structure ko define krte hai.
	-> Ye database entities ya business logic ko represent krte hai.
	Example:
		ErrorViewModel.cs
		public class ErrorViewModel
		{
			public string RequestId { get; set; }
			public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
		}

	📌 Database ka structure yahin represent hota hai


6. Views Folder => Ye folder application ke views ko contain krta hai.
	-> Views user interface ko define krte hai.
	-> Ye HTML templates hote hai jisme dynamic data render hota hai.
	Example:
		Views/Home/Index.cshtml
		@model IEnumerable<Product>
		<h1>Products</h1>
		<ul>
			@foreach(var product in Model)
			{
				<li>@product.Name - @product.Price</li>
			}
		</ul>
	📌 User Interface yahin bnta hai
	📌 Controller ka method → same naam ka View load karta hai



7. wwwroot Folder => Ye folder static files ko contain krta hai.
	-> Jaise CSS,JavaScript,images waghera.
	-> Ye files directly browser ko serve hoti hai without any server-side processing.
	📂 Isme hota hai:
		CSS
		JS
		Images
		Bootstrap

8. _Layout.cshtml => Ye file application ka common layout define krti hai.
	-> Isme header,footer,nav bar waghera hota hai jo har page pr common hota hai.
	-> Views is layout ko inherit krke apna content render krte hai.
	Example:
		<!DOCTYPE html>
		<html>
		<head>
			<title>@ViewData["Title"] - MyApp</title>
			<link rel="stylesheet" href="~/css/site.css" />
		</head>
		<body>
			<header>
				<nav>...</nav>
			</header>
			<main role="main" class="container">
				@RenderBody()
			</main>
			<footer>...</footer>
		</body>
		</html>

9. _ViewImports.cshtml => Ye file views ke liye common namespaces or directives define krti hai.
	-> Isse har view me baar baar same namespaces ko import krne ki zarurat nahi hoti.
	Example:
		@using MyApp.Models
		@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers

10. _ViewStart.cshtml => Ye file views ke liye common settings define krti hai.
	-> Isme default layout set krte hai jo har view me apply hota hai.
	Example:
		@{
			Layout = "_Layout";
			Layout = "_Layout2"; // ye wala uper wale ko overlap kr jayega jb project run hoga
		}	

11. bin/obj Folders => Ye folders compiled binaries or temporary files ko contain krte hai.
	-> Ye files build process ke dauran generate hoti hai.
	-> Inhe manually edit nahi krna chahiye.
	❌ Inko ignore karo
	👉 Build ke time auto generate hota hai

12. 🔄 Request Flow (IMPORTANT 🔁)
	1️ Browser → URL hit
	2️ Program.cs
	3️ Controller
	4️ Model (if needed)
	5️ View return
	6️h Browser ko HTML


	

