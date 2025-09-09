using System;
using System.Threading.Tasks;
using BlackHole.Model;
using BlackHole.Persistance;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace BlackHoleTest
{
    [TestClass]
    public class BlackHoleModelTest
    {
        private BlackHoleModel _model = null!;
        private Table _mockedTable = null!;
        private Mock<IDataAcces> _mock = null!;



        [TestInitialize]
        public void Initialize()
        {
            _mockedTable = new Table(5);

            Int32[,] tablevalue = new Int32[5, 5];
            for(int i = 0; i < 5; i++)
            {
                for(int j= 0; j < 5; j++)
                {
                    tablevalue[i, j] = 0;
                }
            }
            tablevalue[0, 0] = 1;
            tablevalue[0, 4] = 1;
            tablevalue[1, 1] = 1;
            tablevalue[2, 2] = 3;
            tablevalue[2, 3] = 1;
            tablevalue[4, 4] = 2;
            tablevalue[4, 0] = 2;
            tablevalue[3, 3] = 2;
            tablevalue[3, 1] = 2;

            _mockedTable.setvalues(tablevalue);
            

            _mock = new Mock<IDataAcces>();
            _mock.Setup(mock => mock.Load(It.IsAny<String>(), It.IsAny<BlackHoleModel>()))
                .Returns(_mockedTable);

            _model = new BlackHoleModel(5, _mock.Object);

            _model.Sl += new EventHandler<Selection>(SelectionHandle);
            _model.GW += new EventHandler<GameWon>(GameWon);
        }

        [TestMethod]
        public void BalckHoleMoelLoadTest()
        {
            _model.LoadGame(String.Empty);

            
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    Assert.AreEqual(_mockedTable.GetValue(i,j), _model._Table.GetValue(i,j));
                }
            }

            _mock.Verify(dataAccess => dataAccess.Load(String.Empty, _model), Times.Once());

            

        }

        [TestMethod]
        public void BlackHoleModelNewGameTest()
        {
            _model._Table.setup();

            Assert.AreEqual(_model._Table.GetValue(0, 0), 1);
            Assert.AreEqual(_model._Table.GetValue(1, 1), 1);
            Assert.AreEqual(_model._Table.GetValue(0, 4), 1);
            Assert.AreEqual(_model._Table.GetValue(1, 3), 1);
            Assert.AreEqual(_model._Table.GetValue(2, 2), 3);
            Assert.AreEqual(_model._Table.GetValue(4, 4), 2);
            Assert.AreEqual(_model._Table.GetValue(4, 0), 2);
            Assert.AreEqual(_model._Table.GetValue(3, 3), 2);
            Assert.AreEqual(_model._Table.GetValue(3, 1), 2);
        }

        [TestMethod]
        public void BlackHoleModelMoveTest()
        {
            _model._Table.setup();

            _model._Table.move(0, 0, 2, Player.Red);

            Assert.AreEqual(_model._Table.GetValue(0, 0), 0);
            Assert.AreEqual(_model._Table.GetValue(3, 0), 1);
            Assert.AreEqual(_model._Table.GetValue(1, 1), 1);
            Assert.AreEqual(_model._Table.GetValue(0, 4), 1);
            Assert.AreEqual(_model._Table.GetValue(1, 3), 1);
            Assert.AreEqual(_model._Table.GetValue(2, 2), 3);
            Assert.AreEqual(_model._Table.GetValue(4, 4), 2);
            Assert.AreEqual(_model._Table.GetValue(4, 0), 2);
            Assert.AreEqual(_model._Table.GetValue(3, 3), 2);
            Assert.AreEqual(_model._Table.GetValue(3, 1), 2);
        }

        [TestMethod]
        public void BlackHoleModelSelectionTest()
        {
            _model._Table.setup();

            _model.select(0,0);
        }

        private void SelectionHandle(object? sender, Selection e)
        {
            Assert.AreEqual(e.xs[0], 1);
            Assert.AreEqual(e.xs[1], -1);
            Assert.AreEqual(e.xs[2], 0);
            Assert.AreEqual(e.xs[3], -1);
            Assert.AreEqual(e.ys[0], 0);
            Assert.AreEqual(e.ys[1], -1);
            Assert.AreEqual(e.ys[2], 1);
            Assert.AreEqual(e.ys[3], -1);
        }

        [TestMethod]
        public void BlackHoleModelWinTest()
        {
            _model._Table.setup();

            _model.movedirection(1, 3, 2, 3);
            _model.movedirection(4, 4, 4, 3);
            _model.movedirection(2, 3, 2, 2);
            _model.movedirection(4, 1, 4, 2);
            _model.movedirection(1, 1, 2, 1);
            _model.movedirection(4, 4, 4, 3);
            _model.movedirection(2, 1, 2, 2);
            /*
            _model._Table.move(1, 3, 2, Player.Red);
            _model._Table.move(4, 4, -1, Player.Blue);
            _model._Table.move(2, 3, -1, Player.Red);
            _model._Table.move(4, 4, 1, Player.Blue);
            _model._Table.move(1, 1, 2, Player.Red);
            _model._Table.move(4, 4, -1, Player.Blue);
            _model._Table.move(2, 1, 1, Player.Red);
            */
        }

        private void GameWon(object? sender, GameWon e)
        {
            Assert.AreEqual(Player.Red, e.Player);
            Assert.IsTrue(e.IsWon);
        }
    }
}