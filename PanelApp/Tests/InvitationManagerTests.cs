using Moq;

namespace Tests;

[TestClass]
public class InvitationManagerTests
{
    private Mock<> _invitationRepositoryMock;
    private InvitationManager _invitationManager;

    [TestInitialize]
    public void Setup()
    {
        _invitationRepositoryMock = new Mock<IInvitationRepository>();
        _invitationManager = new InvitationManager(_invitationRepositoryMock.Object);
    }

    [TestMethod]
    public void AddInvitation_ShouldGenerateQrCode()
    {
        // Arrange
        var invitation = new Invitation { SecurityCode = "test-code" };
            
        // Act
        _invitationManager.AddInvitation(invitation);
            
        // Assert
        Assert.IsNotNull(invitation.QrCode);
        Assert.IsTrue(invitation.QrCode.Length > 0);
    }
}
}