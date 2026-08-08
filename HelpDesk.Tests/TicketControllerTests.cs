using HelpDesk.Api.Controllers;
using HelpDesk.Api.Models;
using HelpDesk.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace HelpDesk.Tests
{
    public class TicketControllerTests
    {
        private readonly Mock<ITicketRepository> _mockRepo;
        private readonly TicketController _controller;

        public TicketControllerTests()
        {
            _mockRepo = new Mock<ITicketRepository>();
            _controller = new TicketController(_mockRepo.Object);
        }

        private List<Ticket> GetSampleTickets()
        {
            return new List<Ticket>
            {
                new Ticket { Id = 1, Title = "VPN Issue", Description = "Cannot connect to VPN", Priority = "High", Status = "Open", RaisedBy = "Alice", CreatedDate = DateTime.Now },
                new Ticket { Id = 2, Title = "Printer Setup", Description = "Setup wireless printer", Priority = "Low", Status = "In Progress", RaisedBy = "Bob", CreatedDate = DateTime.Now },
                new Ticket { Id = 3, Title = "Password Reset", Description = "Reset Active Directory password", Priority = "Medium", Status = "Closed", RaisedBy = "Charlie", CreatedDate = DateTime.Now }
            };
        }

        // Test Case 1 (Mandatory): GetAllTickets_ReturnsOkResult_WhenTicketsExist
        [Fact]
        public async Task GetAllTickets_ReturnsOkResult_WhenTicketsExist()
        {
            // Arrange
            var sampleTickets = GetSampleTickets();
            _mockRepo.Setup(repo => repo.GetAllTicketsAsync()).ReturnsAsync(sampleTickets);

            // Act
            var result = await _controller.GetAllTickets();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnTickets = Assert.IsType<List<Ticket>>(okResult.Value);
            Assert.Equal(3, returnTickets.Count);
        }

        // Test Case 2 (Mandatory): GetTicketById_ReturnsOkResult_WhenTicketExists
        [Fact]
        public async Task GetTicketById_ReturnsOkResult_WhenTicketExists()
        {
            // Arrange
            var ticket = new Ticket { Id = 1, Title = "VPN Issue", Description = "VPN access error", Priority = "High", Status = "Open", RaisedBy = "Alice" };
            _mockRepo.Setup(repo => repo.GetTicketByIdAsync(1)).ReturnsAsync(ticket);

            // Act
            var result = await _controller.GetTicketById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnTicket = Assert.IsType<Ticket>(okResult.Value);
            Assert.Equal(1, returnTicket.Id);
            Assert.Equal("VPN Issue", returnTicket.Title);
        }

        // Test Case 3 (Mandatory): GetTicketById_ReturnsNotFound_WhenTicketDoesNotExist
        [Fact]
        public async Task GetTicketById_ReturnsNotFound_WhenTicketDoesNotExist()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetTicketByIdAsync(99)).ReturnsAsync((Ticket?)null);

            // Act
            var result = await _controller.GetTicketById(99);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        // Test Case 4 (Mandatory): CreateTicket_ReturnsOkResult_WhenTicketIsCreatedSuccessfully
        [Fact]
        public async Task CreateTicket_ReturnsOkResult_WhenTicketIsCreatedSuccessfully()
        {
            // Arrange
            var newTicket = new Ticket { Title = "Monitor Issue", Description = "Display flicker", Priority = "Low", Status = "Open", RaisedBy = "David" };
            _mockRepo.Setup(repo => repo.CreateTicketAsync(It.IsAny<Ticket>())).ReturnsAsync(10);

            // Act
            var result = await _controller.CreateTicket(newTicket);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnTicket = Assert.IsType<Ticket>(okResult.Value);
            Assert.Equal(10, returnTicket.Id);
            _mockRepo.Verify(repo => repo.CreateTicketAsync(It.IsAny<Ticket>()), Times.Once);
        }

        // Test Case 5 (Mandatory): CreateTicket_ReturnsBadRequest_WhenTicketIsNull
        [Fact]
        public async Task CreateTicket_ReturnsBadRequest_WhenTicketIsNull()
        {
            // Act
            var result = await _controller.CreateTicket(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        // Test Case 6 (Mandatory): GetTicketsByStatus_ReturnsOkResult_WhenMatchingTicketsExist
        [Fact]
        public async Task GetTicketsByStatus_ReturnsOkResult_WhenMatchingTicketsExist()
        {
            // Arrange
            var openTickets = new List<Ticket>
            {
                new Ticket { Id = 1, Title = "VPN Issue", Priority = "High", Status = "Open", RaisedBy = "Alice" }
            };
            _mockRepo.Setup(repo => repo.GetTicketsByStatusAsync("Open")).ReturnsAsync(openTickets);

            // Act
            var result = await _controller.GetTicketsByStatus("Open");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnTickets = Assert.IsType<List<Ticket>>(okResult.Value);
            Assert.Single(returnTickets);
            Assert.Equal("Open", returnTickets[0].Status);
        }

        // Test Case 7 (Optional): UpdateTicket_ReturnsOkResult_WhenUpdateIsSuccessful
        [Fact]
        public async Task UpdateTicket_ReturnsOkResult_WhenUpdateIsSuccessful()
        {
            // Arrange
            var existingTicket = new Ticket { Id = 1, Title = "Old Title", Description = "Old Desc", Priority = "Low", Status = "Open", RaisedBy = "Alice" };
            var updatedTicket = new Ticket { Id = 1, Title = "Updated Title", Description = "Updated Desc", Priority = "High", Status = "In Progress", RaisedBy = "Alice" };

            _mockRepo.Setup(repo => repo.GetTicketByIdAsync(1)).ReturnsAsync(existingTicket);
            _mockRepo.Setup(repo => repo.UpdateTicketAsync(It.IsAny<Ticket>())).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.UpdateTicket(1, updatedTicket);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnTicket = Assert.IsType<Ticket>(okResult.Value);
            Assert.Equal("Updated Title", returnTicket.Title);
            _mockRepo.Verify(repo => repo.UpdateTicketAsync(It.IsAny<Ticket>()), Times.Once);
        }

        // Test Case 8 (Optional): UpdateTicket_ReturnsNotFound_WhenTicketDoesNotExist
        [Fact]
        public async Task UpdateTicket_ReturnsNotFound_WhenTicketDoesNotExist()
        {
            // Arrange
            var ticketToUpdate = new Ticket { Id = 99, Title = "Nonexistent", Description = "Desc", Priority = "Low", Status = "Open", RaisedBy = "Nobody" };
            _mockRepo.Setup(repo => repo.GetTicketByIdAsync(99)).ReturnsAsync((Ticket?)null);

            // Act
            var result = await _controller.UpdateTicket(99, ticketToUpdate);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        // Test Case 9 (Optional): DeleteTicket_ReturnsOkResult_WhenTicketIsDeletedSuccessfully
        [Fact]
        public async Task DeleteTicket_ReturnsOkResult_WhenTicketIsDeletedSuccessfully()
        {
            // Arrange
            var existingTicket = new Ticket { Id = 1, Title = "To Delete", Description = "Desc", Priority = "Low", Status = "Open", RaisedBy = "Alice" };
            _mockRepo.Setup(repo => repo.GetTicketByIdAsync(1)).ReturnsAsync(existingTicket);
            _mockRepo.Setup(repo => repo.DeleteTicketAsync(1)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.DeleteTicket(1);

            // Assert
            Assert.IsType<OkObjectResult>(result);
            _mockRepo.Verify(repo => repo.DeleteTicketAsync(1), Times.Once);
        }

        // Test Case 10 (Optional): DeleteTicket_ReturnsNotFound_WhenTicketDoesNotExist
        [Fact]
        public async Task DeleteTicket_ReturnsNotFound_WhenTicketDoesNotExist()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetTicketByIdAsync(99)).ReturnsAsync((Ticket?)null);

            // Act
            var result = await _controller.DeleteTicket(99);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        // Test Case 11 (Optional): GetAllTickets_ReturnsEmptyList_WhenNoTicketsExist
        [Fact]
        public async Task GetAllTickets_ReturnsEmptyList_WhenNoTicketsExist()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetAllTicketsAsync()).ReturnsAsync(new List<Ticket>());

            // Act
            var result = await _controller.GetAllTickets();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnTickets = Assert.IsType<List<Ticket>>(okResult.Value);
            Assert.Empty(returnTickets);
        }

        // Test Case 12 (Optional): GetTicketsByStatus_ReturnsEmptyList_WhenNoMatchingTicketsExist
        [Fact]
        public async Task GetTicketsByStatus_ReturnsEmptyList_WhenNoMatchingTicketsExist()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetTicketsByStatusAsync("Closed")).ReturnsAsync(new List<Ticket>());

            // Act
            var result = await _controller.GetTicketsByStatus("Closed");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnTickets = Assert.IsType<List<Ticket>>(okResult.Value);
            Assert.Empty(returnTickets);
        }
    }
}
