using Xunit;
using Moq;
using FitnessHubAPI.Models;
using FitnessHubAPI.Repositories;
using FitnessHubAPI.Services;

namespace FitnessHubAPI.Tests.Services;

public class InstructorServiceTests
{
    private readonly Mock<IInstructorRepository> _mockRepository;
    private readonly InstructorService _service;

    public InstructorServiceTests()
    {
        _mockRepository = new Mock<IInstructorRepository>();
        _service = new InstructorService(_mockRepository.Object);
    }

    [Fact]
    public async Task GetInstructorByIdAsync_Success_ReturnsInstructor()
    {
        // Arrange
        var instructorId = 1;
        var expectedInstructor = new Instructor
        {
            Id = instructorId,
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane@example.com",
            Phone = "+1234567890",
            Specialization = "Strength Training",
            ExperienceYears = 5,
            HireDate = DateTime.Now,
            IsActive = true
        };

        _mockRepository.Setup(r => r.GetByIdAsync(instructorId))
            .ReturnsAsync(expectedInstructor);

        // Act
        var result = await _service.GetInstructorByIdAsync(instructorId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(instructorId, result.Id);
        Assert.Equal("Jane", result.FirstName);
        _mockRepository.Verify(r => r.GetByIdAsync(instructorId), Times.Once);
    }

    [Fact]
    public async Task CreateInstructorAsync_Success_ReturnsCreatedInstructor()
    {
        // Arrange
        var instructorDto = new InstructorCreateDto
        {
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane@example.com",
            Phone = "+1234567890",
            Specialization = "Strength Training",
            ExperienceYears = 5
        };

        var createdInstructor = new Instructor
        {
            Id = 1,
            FirstName = instructorDto.FirstName,
            LastName = instructorDto.LastName,
            Email = instructorDto.Email,
            Phone = instructorDto.Phone,
            Specialization = instructorDto.Specialization,
            ExperienceYears = instructorDto.ExperienceYears,
            HireDate = DateTime.Now,
            IsActive = true
        };

        _mockRepository.Setup(r => r.GetByEmailAsync(instructorDto.Email))
            .ReturnsAsync((Instructor?)null);
        _mockRepository.Setup(r => r.CreateAsync(It.IsAny<Instructor>()))
            .ReturnsAsync(createdInstructor);

        // Act
        var result = await _service.CreateInstructorAsync(instructorDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(instructorDto.Email, result.Email);
        Assert.True(result.IsActive);
    }

    [Fact]
    public async Task CreateInstructorAsync_InvalidExperience_ThrowsArgumentException()
    {
        // Arrange
        var instructorDto = new InstructorCreateDto
        {
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane@example.com",
            Phone = "+1234567890",
            Specialization = "Strength Training",
            ExperienceYears = 60
        };

        _mockRepository.Setup(r => r.GetByEmailAsync(instructorDto.Email))
            .ReturnsAsync((Instructor?)null);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.CreateInstructorAsync(instructorDto));
    }
}

