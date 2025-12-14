using Xunit;
using Moq;
using FitnessHubAPI.Models;
using FitnessHubAPI.Repositories;
using FitnessHubAPI.Services;

namespace FitnessHubAPI.Tests.Services;

public class ClientServiceTests
{
    private readonly Mock<IClientRepository> _mockRepository;
    private readonly ClientService _service;

    public ClientServiceTests()
    {
        _mockRepository = new Mock<IClientRepository>();
        _service = new ClientService(_mockRepository.Object);
    }

    [Fact]
    public async Task GetClientByIdAsync_Success_ReturnsClient()
    {
        // Arrange
        var clientId = 1;
        var expectedClient = new Client
        {
            Id = clientId,
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com",
            Phone = "+1234567890",
            DateOfBirth = new DateTime(1990, 1, 1),
            MembershipType = "Premium",
            JoinDate = DateTime.Now,
            IsActive = true
        };

        _mockRepository.Setup(r => r.GetByIdAsync(clientId))
            .ReturnsAsync(expectedClient);

        // Act
        var result = await _service.GetClientByIdAsync(clientId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(clientId, result.Id);
        Assert.Equal("John", result.FirstName);
        _mockRepository.Verify(r => r.GetByIdAsync(clientId), Times.Once);
    }

    [Fact]
    public async Task GetClientByIdAsync_InvalidId_ThrowsArgumentException()
    {
        // Arrange
        var invalidId = -1;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.GetClientByIdAsync(invalidId));
        
        _mockRepository.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task CreateClientAsync_Success_ReturnsCreatedClient()
    {
        // Arrange
        var clientDto = new ClientCreateDto
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com",
            Phone = "+1234567890",
            DateOfBirth = new DateTime(1990, 1, 1),
            MembershipType = "Premium"
        };

        var createdClient = new Client
        {
            Id = 1,
            FirstName = clientDto.FirstName,
            LastName = clientDto.LastName,
            Email = clientDto.Email,
            Phone = clientDto.Phone,
            DateOfBirth = clientDto.DateOfBirth,
            MembershipType = clientDto.MembershipType,
            JoinDate = DateTime.Now,
            IsActive = true
        };

        _mockRepository.Setup(r => r.GetByEmailAsync(clientDto.Email))
            .ReturnsAsync((Client?)null);
        _mockRepository.Setup(r => r.CreateAsync(It.IsAny<Client>()))
            .ReturnsAsync(createdClient);

        // Act
        var result = await _service.CreateClientAsync(clientDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(clientDto.Email, result.Email);
        Assert.True(result.IsActive);
        _mockRepository.Verify(r => r.GetByEmailAsync(clientDto.Email), Times.Once);
        _mockRepository.Verify(r => r.CreateAsync(It.IsAny<Client>()), Times.Once);
    }

    [Fact]
    public async Task CreateClientAsync_DuplicateEmail_ThrowsInvalidOperationException()
    {
        // Arrange
        var clientDto = new ClientCreateDto
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com",
            Phone = "+1234567890",
            DateOfBirth = new DateTime(1990, 1, 1),
            MembershipType = "Premium"
        };

        var existingClient = new Client { Id = 1, Email = clientDto.Email };

        _mockRepository.Setup(r => r.GetByEmailAsync(clientDto.Email))
            .ReturnsAsync(existingClient);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _service.CreateClientAsync(clientDto));
        
        _mockRepository.Verify(r => r.CreateAsync(It.IsAny<Client>()), Times.Never);
    }

    [Fact]
    public async Task CreateClientAsync_InvalidMembershipType_ThrowsArgumentException()
    {
        // Arrange
        var clientDto = new ClientCreateDto
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com",
            Phone = "+1234567890",
            DateOfBirth = new DateTime(1990, 1, 1),
            MembershipType = "Invalid"
        };

        _mockRepository.Setup(r => r.GetByEmailAsync(clientDto.Email))
            .ReturnsAsync((Client?)null);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.CreateClientAsync(clientDto));
    }

    [Fact]
    public async Task UpdateClientAsync_Success_ReturnsUpdatedClient()
    {
        // Arrange
        var clientId = 1;
        var existingClient = new Client
        {
            Id = clientId,
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com",
            Phone = "+1234567890",
            DateOfBirth = new DateTime(1990, 1, 1),
            MembershipType = "Premium",
            JoinDate = DateTime.Now,
            IsActive = true
        };

        var updateDto = new ClientUpdateDto
        {
            FirstName = "Jane"
        };

        _mockRepository.Setup(r => r.GetByIdAsync(clientId))
            .ReturnsAsync(existingClient);
        _mockRepository.Setup(r => r.UpdateAsync(clientId, It.IsAny<Client>()))
            .ReturnsAsync(existingClient);

        // Act
        var result = await _service.UpdateClientAsync(clientId, updateDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Jane", result.FirstName);
        _mockRepository.Verify(r => r.GetByIdAsync(clientId), Times.Once);
        _mockRepository.Verify(r => r.UpdateAsync(clientId, It.IsAny<Client>()), Times.Once);
    }

    [Fact]
    public async Task DeleteClientAsync_Success_ReturnsTrue()
    {
        // Arrange
        var clientId = 1;
        _mockRepository.Setup(r => r.DeleteAsync(clientId))
            .ReturnsAsync(true);

        // Act
        var result = await _service.DeleteClientAsync(clientId);

        // Assert
        Assert.True(result);
        _mockRepository.Verify(r => r.DeleteAsync(clientId), Times.Once);
    }

    [Fact]
    public async Task GetActiveClientsAsync_Success_ReturnsActiveClients()
    {
        // Arrange
        var activeClients = new List<Client>
        {
            new Client { Id = 1, IsActive = true },
            new Client { Id = 2, IsActive = true }
        };

        _mockRepository.Setup(r => r.GetActiveClientsAsync())
            .ReturnsAsync(activeClients);

        // Act
        var result = await _service.GetActiveClientsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.All(result, c => Assert.True(c.IsActive));
        _mockRepository.Verify(r => r.GetActiveClientsAsync(), Times.Once);
    }
}

