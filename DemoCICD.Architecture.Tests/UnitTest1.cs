using DemoCICD.Application.Abstractions.Messages;
using DemoCICD.Presentation;
using FluentAssertions;
using NetArchTest.Rules;

namespace DemoCICD.Architecture.Tests
{
    public class UnitTest1
    {
        private const string DomainNamespace = "DemoCICD.Domain";
        private const string PersistenceNamespace = "DemoCICD.Persistence";
        private const string InfrastructureNamespace = "DemoCICD.Infrastructure";
        private const string ApplicationNamespace = "DemoCICD.Application";
        private const string WebAPINamespace = "DemoCICD.API";
        private const string PresentationNamespace = "DemoCICD.Presentation";

        [Fact]
        public void Domain_Should_Not_HaveDependencyOnOtherProject()
        {
            var assembly = Domain.AssemblyReference.Assembly;
            var otherProjects = new[]
            {
                PersistenceNamespace,
                InfrastructureNamespace,
                ApplicationNamespace,
                WebAPINamespace,
                PresentationNamespace
            };

            var testResult = Types.InAssembly(assembly).ShouldNot()
                .HaveDependencyOnAny(otherProjects).GetResult();

            testResult.IsSuccessful.Should().BeTrue();
        }

        [Fact]
        public void Infrastructure_Should_Not_HaveDependencyOnOtherProject()
        {
            var assembly = Infrastructure.AssemblyReference.Assembly;
            var otherProjects = new[]
            {
                WebAPINamespace,
                PresentationNamespace,
                DomainNamespace,
            };

            var testResult = Types.InAssembly(assembly).ShouldNot()
                .HaveDependencyOnAny(otherProjects).GetResult();

            testResult.IsSuccessful.Should().BeTrue();
        }

        [Fact]
        public void Persistence_Should_Not_HaveDependencyOnOtherProject()
        {
            var assembly = Persistence.AssemblyReference.Assembly;
            var otherProjects = new[]
            {
                InfrastructureNamespace,
                ApplicationNamespace,
                WebAPINamespace,
                PresentationNamespace
            };

            var testResult = Types.InAssembly(assembly).ShouldNot()
                .HaveDependencyOnAny(otherProjects).GetResult();

            testResult.IsSuccessful.Should().BeTrue();
        }

        [Fact]
        public void Application_Should_Not_HaveDependenceOnOtherProject()
        {
            var assembly = Application.AssemblyReference.Assembly;
            var otherProjects = new[]
            {
                PersistenceNamespace,
                InfrastructureNamespace,
                WebAPINamespace,
                PresentationNamespace
            };

            var testResult = Types.InAssembly(assembly).ShouldNot()
                .HaveDependencyOnAny(otherProjects).GetResult();

            testResult.IsSuccessful.Should().BeTrue();
        }

        [Fact]
        public void Presentation_Should_Not_HaveDependenceOnOtherProject()
        {
            var assembly = Presentation.AssemblyReference.Assembly;
            var otherProjects = new[]
            {
                PersistenceNamespace,
                WebAPINamespace,
                DomainNamespace,
            };

            var testResult = Types.InAssembly(assembly).ShouldNot()
                .HaveDependencyOnAny(otherProjects).GetResult();

            testResult.IsSuccessful.Should().BeTrue();
        }

        #region Command

        [Fact]
        public void Command_Should_Have_NamingConventionEndingCommand()
        {
            var assembly = Application.AssemblyReference.Assembly;

            var testResult = Types.InAssembly(assembly)
                .That().ImplementInterface(typeof(ICommand))
                .Should().HaveNameEndingWith("Command")
                .GetResult();

            testResult.IsSuccessful.Should().BeTrue();
        }

        [Fact]
        public void Command_T_Should_Have_NamingConventionEndingCommand()
        {
            var assembly = Application.AssemblyReference.Assembly;

            var testResult = Types.InAssembly(assembly)
                .That().ImplementInterface(typeof(ICommand<>))
                .Should().HaveNameEndingWith("Command")
                .GetResult();

            testResult.IsSuccessful.Should().BeTrue();
        }

        [Fact]
        public void Command_Should_Have_BeSealed()
        {
            var assembly = Application.AssemblyReference.Assembly;

            var testResult = Types.InAssembly(assembly)
                .That().ImplementInterface(typeof(ICommand))
                .Should().BeSealed()
                .GetResult();

            testResult.IsSuccessful.Should().BeTrue();
        }

        [Fact]
        public void Command_T_Should_Have_BeSealed()
        {
            var assembly = Application.AssemblyReference.Assembly;

            var testResult = Types.InAssembly(assembly)
                .That().ImplementInterface(typeof(ICommand<>))
                .Should().BeSealed()
                .GetResult();

            testResult.IsSuccessful.Should().BeTrue();
        }

        [Fact]
        public void Handler_Should_Have_NamingConventionEndingCommandHandler()
        {
            var assembly = Application.AssemblyReference.Assembly;

            var testResult = Types.InAssembly(assembly)
                .That().ImplementInterface(typeof(ICommandHandler<>))
                .Should().HaveNameEndingWith("CommandHandler")
                .GetResult();

            testResult.IsSuccessful.Should().BeTrue();
        }

        [Fact]
        public void Handler_T_Should_Have_NamingConventionEndingCommandHandler()
        {
            var assembly = Application.AssemblyReference.Assembly;

            var testResult = Types.InAssembly(assembly)
                .That().ImplementInterface(typeof(ICommandHandler<,>))
                .Should().HaveNameEndingWith("CommandHandler")
                .GetResult();

            testResult.IsSuccessful.Should().BeTrue();
        }

        [Fact]
        public void Handler_Should_Have_BeSealed()
        {
            var assembly = Application.AssemblyReference.Assembly;

            var testResult = Types.InAssembly(assembly)
                .That().ImplementInterface(typeof(ICommandHandler<>))
                .Should().BeSealed()
                .GetResult();

            testResult.IsSuccessful.Should().BeTrue();
        }

        [Fact]
        public void Handler_T_Should_Have_BeSealed()
        {
            var assembly = Application.AssemblyReference.Assembly;

            var testResult = Types.InAssembly(assembly)
                .That().ImplementInterface(typeof(ICommandHandler<,>))
                .Should().BeSealed()
                .GetResult();

            testResult.IsSuccessful.Should().BeTrue();
        }

        #endregion End Command

        #region Query

        [Fact]
        public void Query_Should_Have_NamingConventionEndingQuery()
        {
            var assembly = Application.AssemblyReference.Assembly;

            var testResult = Types.InAssembly(assembly)
                .That().ImplementInterface(typeof(IQuery<>))
                .Should().HaveNameEndingWith("Query")
                .GetResult();

            testResult.IsSuccessful.Should().BeTrue();
        }

        [Fact]
        public void Query_Should_Have_BeSealed()
        {
            var assembly = Application.AssemblyReference.Assembly;

            var testResult = Types.InAssembly(assembly)
                .That().ImplementInterface(typeof(IQuery<>))
                .Should().BeSealed()
                .GetResult();

            testResult.IsSuccessful.Should().BeTrue();
        }


        [Fact]
        public void Query_Handler_Should_Have_NamingConventionEndingQueryHandler()
        {
            var assembly = Application.AssemblyReference.Assembly;

            var testResult = Types.InAssembly(assembly)
                .That().ImplementInterface(typeof(IQueryHandler<,>))
                .Should().HaveNameEndingWith("QueryHandler")
                .GetResult();

            testResult.IsSuccessful.Should().BeTrue();
        }

        [Fact]
        public void Query_Handler_Should_Have_BeSealed()
        {
            var assembly = Application.AssemblyReference.Assembly;

            var testResult = Types.InAssembly(assembly)
                .That().ImplementInterface(typeof(IQueryHandler<,>))
                .Should().BeSealed()
                .GetResult();

            testResult.IsSuccessful.Should().BeTrue();
        }

        #endregion
    }
}
