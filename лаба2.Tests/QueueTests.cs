using System;
using System.Linq;
using Lab2.Part1;
using Xunit;

namespace Lab2.Tests.Part1
{
    // Тесты конструкторов, свойств, методов и индексатора класса Queue.
    public class QueueBasicTests
    {
        [Fact]
        public void ConstructorWithoutArguments_CreatesEmptyQueue()
        {
            var queue = new Queue();

            Assert.Equal(0, queue.Count);
            Assert.True(queue.IsEmpty);
            Assert.Equal("[]", queue.ToString());
        }

        [Fact]
        public void ParamsConstructor_KeepsOrderFromHeadToTail()
        {
            var queue = new Queue(4, 9, 1);

            Assert.Equal(new[] { 4, 9, 1 }, queue.ToArray());
            Assert.Equal("[4, 9, 1]", queue.ToString());
        }

        [Fact]
        public void CopyConstructor_CreatesIndependentCopy()
        {
            var original = new Queue(1, 2);
            var copy = new Queue(original);

            copy.Enqueue(3);

            Assert.Equal(new[] { 1, 2 }, original.ToArray());
            Assert.Equal(new[] { 1, 2, 3 }, copy.ToArray());
        }

        [Fact]
        public void EnqueueAndDequeue_WorkInFifoOrder()
        {
            var queue = new Queue();
            queue.Enqueue(10);
            queue.Enqueue(20);

            Assert.Equal(10, queue.Dequeue());
            Assert.Equal(20, queue.Dequeue());
            Assert.True(queue.IsEmpty);
        }

        [Fact]
        public void Dequeue_FromEmptyQueue_ThrowsInvalidOperationException()
        {
            Assert.Throws<InvalidOperationException>(() => new Queue().Dequeue());
        }

        [Fact]
        public void Peek_ReturnsHeadWithoutRemoving()
        {
            var queue = new Queue(5, 6);

            Assert.Equal(5, queue.Peek());
            Assert.Equal(2, queue.Count);
        }

        [Fact]
        public void Indexer_ReturnsElementsCountingFromHead()
        {
            var queue = new Queue(4, 9, 1);

            Assert.Equal(4, queue[0]);
            Assert.Equal(9, queue[1]);
            Assert.Equal(1, queue[2]);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(3)]
        public void Indexer_OutOfRange_ThrowsArgumentOutOfRangeException(int index)
        {
            var queue = new Queue(4, 9, 1);

            Assert.Throws<ArgumentOutOfRangeException>(() => queue[index]);
        }
    }

    // Тесты перегруженных операций класса Queue.
    public class QueueOperatorTests
    {
        [Fact]
        public void PlusOperator_AddsItemToTail_AndKeepsOperandUnchanged()
        {
            var queue = new Queue(4, 9);

            Queue result = queue + 7;

            Assert.Equal(new[] { 4, 9, 7 }, result.ToArray());
            Assert.Equal(new[] { 4, 9 }, queue.ToArray());
        }

        [Fact]
        public void PlusAssignment_UsesOverloadedPlus()
        {
            var queue = new Queue(1);

            queue += 2;
            queue += 3;

            Assert.Equal(new[] { 1, 2, 3 }, queue.ToArray());
        }

        [Fact]
        public void DecrementOperator_RemovesHead()
        {
            var queue = new Queue(4, 9, 1);

            --queue;

            Assert.Equal(new[] { 9, 1 }, queue.ToArray());
        }

        [Fact]
        public void DecrementOperator_OnEmptyQueue_ThrowsInvalidOperationException()
        {
            var queue = new Queue();

            Assert.Throws<InvalidOperationException>(() => --queue);
        }

        [Fact]
        public void TrueOperator_EmptyQueue_ConditionIsTrue()
        {
            var queue = new Queue();

            Assert.True(queue ? true : false);
        }

        [Fact]
        public void TrueOperator_NonEmptyQueue_ConditionIsFalse()
        {
            var queue = new Queue(1);

            Assert.False(queue ? true : false);
        }

        [Fact]
        public void TrueOperator_WorksInIfStatement()
        {
            var queue = new Queue(1, 2);
            int iterations = 0;

            // Цикл «пока очередь не пуста»: if (queue) истинно,
            // только когда очередь пустая.
            while (true)
            {
                if (queue)
                {
                    break;
                }

                --queue;
                iterations++;
            }

            Assert.Equal(2, iterations);
        }

        [Fact]
        public void LessOperator_CopiesRightIntoLeftSortedDescending()
        {
            var target = new Queue(100, 200);
            var source = new Queue(9, 1, 7, 3);

            Queue result = target < source;

            Assert.Same(target, result);
            Assert.Equal(new[] { 9, 7, 3, 1 }, target.ToArray());
            // Источник не изменился.
            Assert.Equal(new[] { 9, 1, 7, 3 }, source.ToArray());
        }

        [Fact]
        public void GreaterOperator_CopiesLeftIntoRightSortedDescending()
        {
            var source = new Queue(2, 5, 5, -1);
            var target = new Queue();

            _ = source > target;

            Assert.Equal(new[] { 5, 5, 2, -1 }, target.ToArray());
        }

        [Fact]
        public void LessOperator_SameQueue_SortsItInPlace()
        {
            var queue = new Queue(3, 1, 2);
            // Вторая ссылка на тот же объект.
            Queue sameQueue = queue;

            _ = queue < sameQueue;

            Assert.Equal(new[] { 3, 2, 1 }, queue.ToArray());
        }

        [Fact]
        public void LessOperator_NullOperand_ThrowsArgumentNullException()
        {
            Queue? missing = null;

            Assert.Throws<ArgumentNullException>(() => new Queue() < missing!);
        }

        [Theory]
        [InlineData(new int[0], 0)]
        [InlineData(new[] { 7 }, 1)]
        [InlineData(new[] { 4, 9, 1, 7 }, 4)]
        public void ImplicitIntConversion_ReturnsPower(int[] items, int expected)
        {
            int power = new Queue(items);

            Assert.Equal(expected, power);
        }
    }

    // Тесты методов расширения из статического класса Extensions.
    public class ExtensionsTests
    {
        [Theory]
        [InlineData("lab.final.docx", 3)]
        [InlineData(".hidden", 0)]
        [InlineData("Конец.", 5)]
        [InlineData("без точки", -1)]
        [InlineData("", -1)]
        public void IndexOfFirstDot_ReturnsIndexOrMinusOne(string text, int expected)
        {
            Assert.Equal(expected, text.IndexOfFirstDot());
        }

        [Fact]
        public void IndexOfFirstDot_NullString_ThrowsArgumentNullException()
        {
            string? text = null;

            Assert.Throws<ArgumentNullException>(() => text!.IndexOfFirstDot());
        }

        [Fact]
        public void LastElement_ReturnsTailWithoutChangingQueue()
        {
            var queue = new Queue(4, 9, 1);

            Assert.Equal(1, queue.LastElement());
            Assert.Equal(3, queue.Count);
        }

        [Fact]
        public void LastElement_AfterPlus_ReturnsAddedItem()
        {
            var queue = new Queue(4) + 42;

            Assert.Equal(42, queue.LastElement());
        }

        [Fact]
        public void LastElement_EmptyQueue_ThrowsInvalidOperationException()
        {
            Assert.Throws<InvalidOperationException>(() => new Queue().LastElement());
        }
    }
}
