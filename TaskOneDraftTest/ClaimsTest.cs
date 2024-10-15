using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using Microsoft.Identity.Client;
using TaskOneDraft.Models;
using Xunit;

namespace TaskOneDraftTest
{
    public class ClaimsTest
    {
        [Fact]
        public void Claims_Properties_SetAndGetCorrectly()
        {
            // Arrange
            var claim = new Claims
            {
                Id = 1,
                LecturerID = "200",
                FirstName = "Test",
                LastName = "Testing",
                ClaimsPeriodStart = new DateTime(2024, 1, 1),
                ClaimsPeriodEnd = new DateTime(2024, 1, 31),
                HoursWorked = 40,
                RatePerHour = 60,
                TotalAmount = 2400, // Calculated based on 40 hours * 60 rate per hour
                DescriptionOfWork = "Tut sessions with students",
                SupportingDocuments = new List<IFormFile>(),
                Status = "Approved"
            };

            // Act & Assert
            Assert.Equal(1, claim.Id);
            Assert.Equal("200", claim.LecturerID);
            Assert.Equal("Test", claim.FirstName);
            Assert.Equal("Testing", claim.LastName);
            Assert.Equal(new DateTime(2024, 1, 1), claim.ClaimsPeriodStart);
            Assert.Equal(new DateTime(2024, 1, 31), claim.ClaimsPeriodEnd);
            Assert.Equal(40, claim.HoursWorked);
            Assert.Equal(60, claim.RatePerHour);
            Assert.Equal(2400, claim.TotalAmount);
            Assert.Equal("Tut sessions with students", claim.DescriptionOfWork);
            Assert.Empty(claim.SupportingDocuments);
            Assert.Equal("Approved", claim.Status);
        }//method ends
        [Fact]
        public void Status_DefaultedValue()
        {
            var claim = new Claims();
            Assert.Equal("Pending", claim.Status);
        }

        //testing a test
        public void SupportingDocs_NotMapped()
        {
            //arrange
            var property = typeof(Claims).GetProperty(nameof(Claims.SupportingDocuments));
            //act
            var notMapped = property.GetCustomAttributes(typeof(NotMappedAttribute), false);
            //assert
            Assert.NotEmpty(notMapped);
        }
    }
}

