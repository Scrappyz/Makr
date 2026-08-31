using Makr.Engine.Generation.Constants;
using Makr.Engine.Generation.Enums;
using Makr.Engine.Generation.Models;
using Makr.Engine.Generation.Pipeline;
using Makr.Engine.Manifest.Models;
using Makr.Engine.Shared.Constants;
using System.Text.Json;
using Xunit;

namespace Makr.Engine.Tests.Generation.Pipeline
{
    public sealed class ManifestModifierTest
    {
        private readonly ManifestModifier _sut = new();

        #region Selection

        [Fact]
        public void Apply_SelectionReplace_ReplacesEntireSelection()
        {
            // Arrange
            var generation = new TemplateGeneration
            {
                Selection = new PathSelect
                {
                    Include = ["old-include/**"],
                    Exclude = ["old-exclude/**"]
                }
            };

            List<TemplateModifier> modifiers =
            [
                Modifier(
                    ModifierTarget.Selection,
                    ModifierOperation.Replace,
                    new
                    {
                        include = new[] { "src/**" },
                        exclude = new[] { "tests/**", "bin/**" }
                    })
            ];

            // Act
            _sut.Apply(generation, modifiers);

            // Assert
            Assert.Equal(
                ["src/**"],
                generation.Selection.Include);

            Assert.Equal(
                ["tests/**", "bin/**"],
                generation.Selection.Exclude);
        }

        [Fact]
        public void Apply_SelectionReplaceWithNullValue_ReplacesWithEmptySelection()
        {
            // Arrange
            var generation = new TemplateGeneration
            {
                Selection = new PathSelect
                {
                    Include = ["src/**"],
                    Exclude = ["tests/**"]
                }
            };

            List<TemplateModifier> modifiers =
            [
                Modifier(
                    ModifierTarget.Selection,
                    ModifierOperation.Replace,
                    null)
            ];

            // Act
            _sut.Apply(generation, modifiers);

            // Assert
            Assert.Empty(generation.Selection.Include);
            Assert.Empty(generation.Selection.Exclude);
        }

        #endregion

        #region Selection Include - Replace

        [Fact]
        public void Apply_SelectionIncludeReplace_ReplacesIncludeList()
        {
            // Arrange
            var generation = CreateGeneration(
                include:
                [
                    "old/**",
                    "legacy/**"
                ]);

            List<TemplateModifier> modifiers =
            [
                Modifier(
                    ModifierTarget.SelectionInclude,
                    ModifierOperation.Replace,
                    new[]
                    {
                        "src/**",
                        "assets/**"
                    })
            ];

            // Act
            _sut.Apply(generation, modifiers);

            // Assert
            Assert.Equal(
                ["src/**", "assets/**"],
                generation.Selection.Include);
        }

        [Fact]
        public void Apply_SelectionIncludeReplace_DoesNotModifyExclude()
        {
            // Arrange
            var generation = CreateGeneration(
                include: ["old/**"],
                exclude: ["tests/**"]);

            List<TemplateModifier> modifiers =
            [
                Modifier(
                    ModifierTarget.SelectionInclude,
                    ModifierOperation.Replace,
                    new[]
                    {
                        "src/**"
                    })
            ];

            // Act
            _sut.Apply(generation, modifiers);

            // Assert
            Assert.Equal(
                ["src/**"],
                generation.Selection.Include);

            Assert.Equal(
                ["tests/**"],
                generation.Selection.Exclude);
        }

        #endregion

        #region Selection Include - Add

        [Fact]
        public void Apply_SelectionIncludeAdd_AppendsValues()
        {
            // Arrange
            var generation = CreateGeneration(
                include:
                [
                    "src/**"
                ]);

            List<TemplateModifier> modifiers =
            [
                Modifier(
                    ModifierTarget.SelectionInclude,
                    ModifierOperation.Add,
                    new[]
                    {
                        "assets/**",
                        "generated/**"
                    })
            ];

            // Act
            _sut.Apply(generation, modifiers);

            // Assert
            Assert.Equal(
                [
                    "src/**",
                    "assets/**",
                    "generated/**"
                ],
                generation.Selection.Include);
        }

        [Fact]
        public void Apply_SelectionIncludeAdd_DoesNotModifyExclude()
        {
            // Arrange
            var generation = CreateGeneration(
                include: ["src/**"],
                exclude: ["tests/**"]);

            List<TemplateModifier> modifiers =
            [
                Modifier(
                    ModifierTarget.SelectionInclude,
                    ModifierOperation.Add,
                    new[]
                    {
                        "assets/**"
                    })
            ];

            // Act
            _sut.Apply(generation, modifiers);

            // Assert
            Assert.Equal(
                ["src/**", "assets/**"],
                generation.Selection.Include);

            Assert.Equal(
                ["tests/**"],
                generation.Selection.Exclude);
        }

        #endregion

        #region Selection Include - Remove

        [Fact]
        public void Apply_SelectionIncludeRemove_RemovesMatchingValues()
        {
            // Arrange
            var generation = CreateGeneration(
                include:
                [
                    "src/**",
                    "tests/**",
                    "assets/**"
                ]);

            List<TemplateModifier> modifiers =
            [
                Modifier(
                    ModifierTarget.SelectionInclude,
                    ModifierOperation.Remove,
                    new[]
                    {
                        "tests/**",
                        "assets/**"
                    })
            ];

            // Act
            _sut.Apply(generation, modifiers);

            // Assert
            Assert.Equal(
                ["src/**"],
                generation.Selection.Include);
        }

        [Fact]
        public void Apply_SelectionIncludeRemove_ValueDoesNotExist_LeavesListUnchanged()
        {
            // Arrange
            var generation = CreateGeneration(
                include:
                [
                    "src/**",
                    "assets/**"
                ]);

            List<TemplateModifier> modifiers =
            [
                Modifier(
                    ModifierTarget.SelectionInclude,
                    ModifierOperation.Remove,
                    new[]
                    {
                        "missing/**"
                    })
            ];

            // Act
            _sut.Apply(generation, modifiers);

            // Assert
            Assert.Equal(
                ["src/**", "assets/**"],
                generation.Selection.Include);
        }

        #endregion

        #region Selection Exclude - Replace

        [Fact]
        public void Apply_SelectionExcludeReplace_ReplacesExcludeList()
        {
            // Arrange
            var generation = CreateGeneration(
                exclude:
                [
                    "old/**"
                ]);

            List<TemplateModifier> modifiers =
            [
                Modifier(
                    ModifierTarget.SelectionExclude,
                    ModifierOperation.Replace,
                    new[]
                    {
                        ".makr",
                        ".makr/**"
                    })
            ];

            // Act
            _sut.Apply(generation, modifiers);

            // Assert
            Assert.Equal(
                [".makr", ".makr/**"],
                generation.Selection.Exclude);
        }

        [Fact]
        public void Apply_SelectionExcludeReplace_DoesNotModifyInclude()
        {
            // Arrange
            var generation = CreateGeneration(
                include: ["src/**"],
                exclude: ["old/**"]);

            List<TemplateModifier> modifiers =
            [
                Modifier(
                    ModifierTarget.SelectionExclude,
                    ModifierOperation.Replace,
                    new[]
                    {
                        "tests/**"
                    })
            ];

            // Act
            _sut.Apply(generation, modifiers);

            // Assert
            Assert.Equal(
                ["src/**"],
                generation.Selection.Include);

            Assert.Equal(
                ["tests/**"],
                generation.Selection.Exclude);
        }

        #endregion

        #region Selection Exclude - Add

        [Fact]
        public void Apply_SelectionExcludeAdd_AppendsValues()
        {
            // Arrange
            var generation = CreateGeneration(
                exclude:
                [
                    ".makr"
                ]);

            List<TemplateModifier> modifiers =
            [
                Modifier(
                    ModifierTarget.SelectionExclude,
                    ModifierOperation.Add,
                    new[]
                    {
                        ".makr/**",
                        "bin/**"
                    })
            ];

            // Act
            _sut.Apply(generation, modifiers);

            // Assert
            Assert.Equal(
                [
                    ".makr",
                    ".makr/**",
                    "bin/**"
                ],
                generation.Selection.Exclude);
        }

        #endregion

        #region Selection Exclude - Remove

        [Fact]
        public void Apply_SelectionExcludeRemove_RemovesMatchingValues()
        {
            // Arrange
            var generation = CreateGeneration(
                exclude:
                [
                    ".makr",
                    ".makr/**",
                    "bin/**"
                ]);

            List<TemplateModifier> modifiers =
            [
                Modifier(
                    ModifierTarget.SelectionExclude,
                    ModifierOperation.Remove,
                    new[]
                    {
                        ".makr",
                        "bin/**"
                    })
            ];

            // Act
            _sut.Apply(generation, modifiers);

            // Assert
            Assert.Equal(
                [".makr/**"],
                generation.Selection.Exclude);
        }

        [Fact]
        public void Apply_SelectionExcludeRemove_ValueDoesNotExist_LeavesListUnchanged()
        {
            // Arrange
            var generation = CreateGeneration(
                exclude:
                [
                    ".makr",
                    ".makr/**"
                ]);

            List<TemplateModifier> modifiers =
            [
                Modifier(
                    ModifierTarget.SelectionExclude,
                    ModifierOperation.Remove,
                    new[]
                    {
                        "missing/**"
                    })
            ];

            // Act
            _sut.Apply(generation, modifiers);

            // Assert
            Assert.Equal(
                [".makr", ".makr/**"],
                generation.Selection.Exclude);
        }

        #endregion

        #region Multiple Modifiers

        [Fact]
        public void Apply_MultipleModifiers_AppliesInOrder()
        {
            // Arrange
            var generation = CreateGeneration(
                include:
                [
                    "initial/**"
                ]);

            List<TemplateModifier> modifiers =
            [
                Modifier(
                    ModifierTarget.SelectionInclude,
                    ModifierOperation.Replace,
                    new[]
                    {
                        "src/**"
                    }),

                Modifier(
                    ModifierTarget.SelectionInclude,
                    ModifierOperation.Add,
                    new[]
                    {
                        "assets/**",
                        "generated/**"
                    }),

                Modifier(
                    ModifierTarget.SelectionInclude,
                    ModifierOperation.Remove,
                    new[]
                    {
                        "assets/**"
                    })
            ];

            // Act
            _sut.Apply(generation, modifiers);

            // Assert
            Assert.Equal(
                [
                    "src/**",
                    "generated/**"
                ],
                generation.Selection.Include);
        }

        [Fact]
        public void Apply_IncludeAndExcludeModifiers_ModifiesBothLists()
        {
            // Arrange
            var generation = CreateGeneration();

            List<TemplateModifier> modifiers =
            [
                Modifier(
                    ModifierTarget.SelectionInclude,
                    ModifierOperation.Add,
                    new[]
                    {
                        "src/**"
                    }),

                Modifier(
                    ModifierTarget.SelectionExclude,
                    ModifierOperation.Add,
                    new[]
                    {
                        "tests/**"
                    })
            ];

            // Act
            _sut.Apply(generation, modifiers);

            // Assert
            Assert.Equal(
                ["src/**"],
                generation.Selection.Include);

            Assert.Equal(
                ["tests/**"],
                generation.Selection.Exclude);
        }

        #endregion

        #region Invalid Targets

        [Fact]
        public void Apply_InvalidTarget_DoesNotModifyGeneration()
        {
            // Arrange
            var generation = CreateGeneration(
                include: ["src/**"],
                exclude: ["tests/**"]);

            List<TemplateModifier> modifiers =
            [
                Modifier(
                    "invalid.target",
                    ModifierOperation.Replace,
                    new[]
                    {
                        "something/**"
                    })
            ];

            // Act
            _sut.Apply(generation, modifiers);

            // Assert
            Assert.Equal(
                ["src/**"],
                generation.Selection.Include);

            Assert.Equal(
                ["tests/**"],
                generation.Selection.Exclude);
        }

        [Fact]
        public void Apply_InvalidTarget_StopsProcessingRemainingModifiers()
        {
            // Arrange
            var generation = CreateGeneration();

            List<TemplateModifier> modifiers =
            [
                Modifier(
                    "invalid.target",
                    ModifierOperation.Replace,
                    new[]
                    {
                        "invalid/**"
                    }),

                Modifier(
                    ModifierTarget.SelectionInclude,
                    ModifierOperation.Add,
                    new[]
                    {
                        "src/**"
                    })
            ];

            // Act
            _sut.Apply(generation, modifiers);

            // Assert
            Assert.Empty(generation.Selection.Include);
        }

        #endregion

        #region Unsupported Operations

        [Fact]
        public void Apply_SelectionAdd_DoesNotModifySelection()
        {
            // selection only supports Replace.

            // Arrange
            var generation = CreateGeneration(
                include: ["src/**"],
                exclude: ["tests/**"]);

            List<TemplateModifier> modifiers =
            [
                Modifier(
                    ModifierTarget.Selection,
                    ModifierOperation.Add,
                    new
                    {
                        include = new[] { "generated/**" }
                    })
            ];

            // Act
            _sut.Apply(generation, modifiers);

            // Assert
            Assert.Equal(
                ["src/**"],
                generation.Selection.Include);

            Assert.Equal(
                ["tests/**"],
                generation.Selection.Exclude);
        }

        #endregion

        #region Empty Input

        [Fact]
        public void Apply_EmptyModifierList_DoesNotModifyGeneration()
        {
            // Arrange
            var generation = CreateGeneration(
                include: ["src/**"],
                exclude: ["tests/**"]);

            // Act
            _sut.Apply(
                generation,
                []);

            // Assert
            Assert.Equal(
                ["src/**"],
                generation.Selection.Include);

            Assert.Equal(
                ["tests/**"],
                generation.Selection.Exclude);
        }

        #endregion

        #region Helpers

        private static TemplateGeneration CreateGeneration(
            IEnumerable<string>? include = null,
            IEnumerable<string>? exclude = null)
        {
            return new TemplateGeneration
            {
                Selection = new PathSelect
                {
                    Include = include?.ToList() ?? [],
                    Exclude = exclude?.ToList() ?? []
                }
            };
        }

        private static TemplateModifier Modifier(
            string target,
            ModifierOperation operation,
            object? value)
        {
            return new TemplateModifier
            {
                Target = new ModifierTargetPath(
                    target,
                    []),

                Operation = operation,

                Value = value is null
                    ? null
                    : JsonSerializer.SerializeToElement(
                        value,
                        MakrJsonOptions.Default)
            };
        }

        #endregion
    }
}