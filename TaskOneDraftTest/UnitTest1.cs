using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Moq;
using TaskOneDraft.Areas.Identity.Data;
using TaskOneDraft.Controllers;
using TaskOneDraft.Models;
using Xunit; 

namespace TaskOneDraftTest
{
    public class ClaimsControllerTests
    {
        // Arrange: Declare the controller, context, and mock environment
        private readonly ClaimsController _controller;
        private readonly ApplicationDbContext _context;
        private readonly Mock<IWebHostEnvironment> _mockEnv;

        public ClaimsControllerTests()
        {
            // Setup the in-memory database for testing
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TaskOneDraft")
                .Options;

            // Initialize the DbContext with in-memory database
            _context = new ApplicationDbContext(options);

            // Mock the IWebHostEnvironment
            _mockEnv = new Mock<IWebHostEnvironment>();
            _mockEnv.Setup(env => env.WebRootPath).Returns("C:\\fakepath");

            // Initialize the ClaimsController with the mocked environment and in-memory context
            _controller = new ClaimsController(_context, _mockEnv.Object);

            //Set up temp data
            var tempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>());
            _controller.TempData = tempData;
        }

        // Set up the first unit test
        [Fact]
        public async Task ClaimsPost_ValidModel_RedirectToClaimsSubmitted()
        {
            //AAA -- arrange, act, assert

            // arrange
            var claims = new Claims
            {
                LecturerID = "123",
                FirstName = "John",
                LastName = "Smith",
                ClaimsPeriodStart = DateTime.Now.AddDays(-7),
                ClaimsPeriodEnd = DateTime.Now,
                HoursWorked = 5,
                RatePerHour = 100,
                DescriptionOfWork = "Testing db entry",
                FilePath = "yghjdvfjhdf",
                SupportingDocuments = new List<IFormFile>(),
                Status = "Pending"
            };

            //act
            var result = await _controller.Claims(claims);

            //assertions
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("ClaimSubmitted", redirectResult.ActionName);
            //CHECKS THAT 1 VALUE GOT ADDED TO THE DB 
            Assert.Equal(1, _context.Claims.Count());
        }

        // invalid claims
        [Fact]
        public async Task ClaimsPost_InvalidModel_ReturnsView()
        {
            //arrange
            var claims = new Claims
            {
                LecturerID = "",
                FirstName = "",
                LastName = "",
                ClaimsPeriodStart = DateTime.Now.AddDays(-7),
                ClaimsPeriodEnd = DateTime.Now,
                HoursWorked = 10,
                RatePerHour = 50,
                DescriptionOfWork = "Testing",
                FilePath = "yghjdvfjhdf",
                SupportingDocuments = new List<IFormFile>(),
                Status = ""
            };

            //act - pull the model - error to make the model valid
            _controller.ModelState.AddModelError("FirstName", "Required");
                var result = await _controller.Claims(claims);

            //assert
            var viewResult = Assert.IsType<ViewResult>(result);
            //ensures that the model returned back
            Assert.IsType<Claims>(viewResult.Model);
            Assert.False(_controller.ModelState.IsValid);
        }
        [Fact]
        public async Task Approve_ClaimFound_RedirectToList()
        {
            // Arrange
            var claim = new Claims
            {
                LecturerID = "200",
                FirstName = "Test",
                LastName = "Testing",
                ClaimsPeriodStart = DateTime.Now.AddDays(-7),
                ClaimsPeriodEnd = DateTime.Now,
                HoursWorked = 10,
                RatePerHour = 50,
                DescriptionOfWork = "Valid Claim",
                FilePath = "yghjdvfjhdf",
                SupportingDocuments = new List<IFormFile>(),
                Status = "Pending"
            };
            _context.Claims.Add(claim);
            _context.SaveChanges();

            // Act
            var result = await _controller.Approve(claim.Id);  // Await the async method

            // Assert
            var updatedClaim = _context.Claims.Find(claim.Id); // Fetch updated claim
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);  // Assert the result is a RedirectToActionResult
            Assert.Equal("List", redirectResult.ActionName);  // Ensure it redirects to the "List" action
            Assert.Equal("Approved", updatedClaim.Status);  // Check that the status was updated to "Approved"
            Assert.Equal("Claim has been approved", _controller.TempData["Message"]);  // Check the TempData message
            Assert.Equal("success", _controller.TempData["MessageType"]);  // Check the TempData message type
        }


    }
}

