using Microsoft.AspNetCore.Http;
using NSubstitute;
using System.Security.Claims;
using System.Security.Principal;

namespace IntraDotNet.AspNetCore.Middleware.Tests
{
    public class WindowsImpersonationMiddlewareTest
    {
        [Fact(Skip = "Cannot auth with LDAP in GitHub Actions")]
        public async Task InvokeAsync_WithWindowsIdentity_RunsImpersonated()
        {
            // Arrange
            var next = Substitute.For<RequestDelegate>();
            var middleware = new WindowsImpersonationMiddleware(next);

            var context = Substitute.For<HttpContext>();
            var user = Substitute.For<ClaimsPrincipal>();
#pragma warning disable CA1416 // WindowsIdentity is only supported on Windows; this test is skipped.
            var windowsIdentity = Substitute.For<WindowsIdentity>("SYSTEM");
#pragma warning restore CA1416

            user.Identity.Returns(windowsIdentity);
            context.User.Returns(user);

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            await next.Received(1).Invoke(context);
        }

        [Fact]
        public async Task InvokeAsync_WithoutWindowsIdentity_CallsNext()
        {
            // Arrange
            var next = Substitute.For<RequestDelegate>();
            var middleware = new WindowsImpersonationMiddleware(next);

            var context = Substitute.For<HttpContext>();
            var user = Substitute.For<ClaimsPrincipal>();
            var identity = Substitute.For<IIdentity>();

            user.Identity.Returns(identity);
            context.User.Returns(user);

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            await next.Received(1).Invoke(context);
        }

        [Fact]
        public async Task InvokeAsync_NullIdentity_CallsNext()
        {
            // Arrange
            var next = Substitute.For<RequestDelegate>();
            var middleware = new WindowsImpersonationMiddleware(next);

            var context = Substitute.For<HttpContext>();
            var user = Substitute.For<ClaimsPrincipal>();

            user.Identity.Returns((IIdentity?)null);
            context.User.Returns(user);

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            await next.Received(1).Invoke(context);
        }

        [Fact]
        public async Task InvokeAsync_NullUser_CallsNext()
        {
            // Arrange
            var next = Substitute.For<RequestDelegate>();
            var middleware = new WindowsImpersonationMiddleware(next);

            var context = Substitute.For<HttpContext>();

            context.User.Returns((ClaimsPrincipal?)null);

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            await next.Received(1).Invoke(context);
        }
    }
}