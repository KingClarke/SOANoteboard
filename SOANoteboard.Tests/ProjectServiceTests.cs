using Moq;
using SOANoteboard.Dtos;
using SOANoteboard.Exceptions;
using SOANoteboard.Interfaces;
using SOANoteboard.Models;
using SOANoteboard.Services;

namespace SOANoteboard.Tests
{

    // Unit tests for ProjectService
    //Mock Repository
    public class ProjectServiceTests
    {
        private const int OwnerId = 1;

        private static (ProjectService Service, Mock<IProjectRepository> Repo) CreateService()
        {
            var repo = new Mock<IProjectRepository>();
            return (new ProjectService(repo.Object), repo);
        }

        private static Project ExistingProject(int id = 1, int ownerId = OwnerId, string name = "Thesis")
            => new()
            {
                Id = id,
                OwnerId = ownerId,
                Name = name,
                Description = null,
                CreatedAt = DateTimeOffset.UtcNow
            };

        [Fact]
        public async Task CreateAsync_WhenNameAlreadyExists_ThrowsConflict()
        {
            // Arrange
            var (service, repo) = CreateService();
            repo.Setup(r => r.NameExistsAsync(OwnerId, "Thesis", null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            // Act + Assert
            await Assert.ThrowsAsync<ConflictException>(
                () => service.CreateAsync(OwnerId, new CreateProjectDto("Thesis", null)));
        }

        [Fact]
        public async Task CreateAsync_WhenNameIsNew_TrimsNameAndPersistsProject()
        {
            // Arrange
            var (service, repo) = CreateService();
            repo.Setup(r => r.NameExistsAsync(OwnerId, It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            // Act
            var result = await service.CreateAsync(OwnerId, new CreateProjectDto("  New Project  ", "desc"));

            // Assert
            Assert.Equal("New Project", result.Name);
            Assert.Equal(0, result.TaskCount);
            repo.Verify(r => r.AddAsync(
                It.Is<Project>(p => p.OwnerId == OwnerId && p.Name == "New Project"),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task FindAsync_WhenProjectDoesNotExist_ThrowsNotFound()
        {
            // Arrange
            var (service, repo) = CreateService();
            repo.Setup(r => r.FindAsync(99, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Project?)null);

            // Act + Assert
            await Assert.ThrowsAsync<NotFoundException>(() => service.FindAsync(OwnerId, 99));
        }

        [Fact]
        public async Task FindAsync_WhenProjectBelongsToAnotherUser_ThrowsNotFound()
        {
            // Arrange
            var (service, repo) = CreateService();
            repo.Setup(r => r.FindAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(ExistingProject(ownerId: 2));

            // Act + Assert
            await Assert.ThrowsAsync<NotFoundException>(() => service.FindAsync(OwnerId, 1));
        }

        [Fact]
        public async Task UpdateAsync_WhenNewNameUsedByAnotherProject_ThrowsConflict()
        {
            // Arrange
            var (service, repo) = CreateService();
            repo.Setup(r => r.FindAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(ExistingProject());
            repo.Setup(r => r.NameExistsAsync(OwnerId, "Taken", 1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            // Act + Assert
            await Assert.ThrowsAsync<ConflictException>(
                () => service.UpdateAsync(OwnerId, 1, new UpdateProjectDto("Taken", null)));
        }

        [Fact]
        public async Task UpdateAsync_WhenValid_UpdatesFieldsAndSaves()
        {
            // Arrange
            var (service, repo) = CreateService();
            repo.Setup(r => r.FindAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(ExistingProject());
            repo.Setup(r => r.NameExistsAsync(OwnerId, "Renamed", 1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            // Act
            var result = await service.UpdateAsync(OwnerId, 1, new UpdateProjectDto("Renamed", "new desc"));

            // Assert
            Assert.Equal("Renamed", result.Name);
            Assert.Equal("new desc", result.Description);
            repo.Verify(r => r.UpdateAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_WhenOwned_DeletesProject()
        {
            // Arrange
            var (service, repo) = CreateService();
            repo.Setup(r => r.FindAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(ExistingProject());

            // Act
            await service.DeleteAsync(OwnerId, 1);

            // Assert
            repo.Verify(r => r.DeleteAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_WhenNotOwned_ThrowsNotFoundAndDoesNotDelete()
        {
            // Arrange
            var (service, repo) = CreateService();
            repo.Setup(r => r.FindAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(ExistingProject(ownerId: 2));

            // Act + Assert
            await Assert.ThrowsAsync<NotFoundException>(() => service.DeleteAsync(OwnerId, 1));

            repo.Verify(r => r.DeleteAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task ListAsync_ReturnsMappedDtosForOwner()
        {
            // Arrange
            var (service, repo) = CreateService();
            repo.Setup(r => r.ListForOwnerAsync(OwnerId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Project>
                {
                    ExistingProject(id: 1, name: "Alpha"),
                    ExistingProject(id: 2, name: "Beta")
                });

            // Act
            var result = await service.ListAsync(OwnerId);

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Equal("Alpha", result[0].Name);
            Assert.Equal("Beta", result[1].Name);
        }
    }
}
