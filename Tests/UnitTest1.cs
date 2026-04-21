using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using zd;

namespace Tests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void Test_AddValid_ObjectAdded_AverageChanges()
        {
            // Arrange
            var obj = new RoadCover("Асфальт", 100, 2.0); // Q = 200

            // Act
            RoadCover.AddValid(obj);

            // Assert: Проверяем, что среднее стало 200 (значит объект добавился)
            Assert.AreEqual(200.0, RoadCover.GetAverageQ(), 0.01);
        }

        [TestMethod]
        public void Test_AddValid_InvalidObject_AverageNotChanges()
        {
            // Arrange
            var obj = new RoadCover("", 100, 2.0); // Не валидный

            // Act
            RoadCover.AddValid(obj);

            // Assert: Среднее должно остаться 0
            Assert.AreEqual(0.0, RoadCover.GetAverageQ(), 0.01);
        }

        [TestMethod]
        public void Test_RemoveAt_ObjectRemoved_AverageReturnsToZero()
        {
            // Arrange
            RoadCover.AddValid(new RoadCover("Асфальт", 100, 2.0));

            // Act
            RoadCover.RemoveAt(0);

            // Assert: Список пуст, среднее 0
            Assert.AreEqual(0.0, RoadCover.GetAverageQ(), 0.01);
        }

        [TestMethod]
        public void Test_GetQ_BaseClass()
        {
            var obj = new RoadCover("Test", 10, 5);
            Assert.AreEqual(50.0, obj.GetQ(), 0.01);
        }

        [TestMethod]
        public void Test_GetQp_ChildClass_P_Less10()
        {
            var obj = new RoadCoverWithGrip("Test", 10, 2, 5);
            // Q=20, Qp = 20*1.1 + 5*9 = 22 + 45 = 67
            Assert.AreEqual(67.0, obj.GetQ(), 0.01);
        }

        [TestMethod]
        public void Test_GetQp_ChildClass_P_Greater10()
        {
            var obj = new RoadCoverWithGrip("Test", 10, 2, 15);
            // Q=20, Qp = 20*1.3 + 15*10 = 26 + 150 = 176
            Assert.AreEqual(176.0, obj.GetQ(), 0.01);
        }

        [TestMethod]
        public void Test_IsValid_BaseClass_Valid()
        {
            var obj = new RoadCover("Ok", 10, 1);
            Assert.IsTrue(obj.IsValid());
        }

        [TestMethod]
        public void Test_IsValid_BaseClass_Invalid()
        {
            var obj = new RoadCover("", 10, 1);
            Assert.IsFalse(obj.IsValid());
        }

        [TestMethod]
        public void Test_IsValid_ChildClass_InvalidP()
        {
            var obj = new RoadCoverWithGrip("Ok", 10, 1, -5);
            Assert.IsFalse(obj.IsValid());
        }
    }
}
