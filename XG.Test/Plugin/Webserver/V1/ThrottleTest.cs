//
//  ThrottleTest.cs
//  This file is part of XG - XDCC Grabscher
//  http://www.larsformella.de/lang/en/portfolio/programme-software/xg
//
//  This program is free software; you can redistribute it and/or modify
//  it under the terms of the GNU General Public License as published by
//  the Free Software Foundation; either version 2 of the License, or
//  (at your option) any later version.
//
//  This program is distributed in the hope that it will be useful,
//  but WITHOUT ANY WARRANTY; without even the implied warranty of
//  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
//  GNU General Public License for more details.
//
//  You should have received a copy of the GNU General Public License
//  along with this program; if not, write to the Free Software
//  Foundation, Inc., 59 Temple Place, Suite 330, Boston, MA 02111-1307 USA
//

using System;
using NUnit.Framework;
using XG.Plugin.Webserver.V1;

namespace XG.Test.Plugin.Webserver.V1
{
	[TestFixture]
	public class ThrottleTest
	{
		DateTime _now;
		Throttle<string> _throttle;

		[SetUp]
		public void SetUp()
		{
			_now = new DateTime(2026, 12, 19, 12, 0, 0, DateTimeKind.Utc);
			_throttle = new Throttle<string>(TimeSpan.FromSeconds(1), () => _now);
		}

		void Wait(int aMilliseconds)
		{
			_now = _now.AddMilliseconds(aMilliseconds);
		}

		[Test]
		public void TheFirstGoesAtOnceAndTheLastOneWins()
		{
			Assert.IsTrue(_throttle.Offer("bot:1", "a"));
			Wait(100);
			Assert.IsFalse(_throttle.Offer("bot:1", "b"));
			Wait(100);
			Assert.IsFalse(_throttle.Offer("bot:1", "c"));
			// the second is not over
			CollectionAssert.IsEmpty(_throttle.Due());

			Wait(800);
			CollectionAssert.AreEqual(new[] { "c" }, _throttle.Due());
			CollectionAssert.IsEmpty(_throttle.Due());
		}

		[Test]
		public void AtMostOneASecond()
		{
			Assert.IsTrue(_throttle.Offer("file:1", "1"));
			Wait(500);
			Assert.IsFalse(_throttle.Offer("file:1", "2"));
			Wait(500);
			CollectionAssert.AreEqual(new[] { "2" }, _throttle.Due());
			// sent just now, so the next waits again
			Wait(100);
			Assert.IsFalse(_throttle.Offer("file:1", "3"));
			Wait(500);
			CollectionAssert.IsEmpty(_throttle.Due());
			Wait(400);
			CollectionAssert.AreEqual(new[] { "3" }, _throttle.Due());
		}

		[Test]
		public void KeysAreIndependent()
		{
			Assert.IsTrue(_throttle.Offer("bot:1", "a"));
			Assert.IsTrue(_throttle.Offer("bot:2", "a"));
			Assert.IsTrue(_throttle.Offer("file:1", "a"));
			Assert.IsFalse(_throttle.Offer("bot:1", "b"));
			Wait(1000);
			CollectionAssert.AreEqual(new[] { "b" }, _throttle.Due());
		}

		[Test]
		public void AfterAQuietSecondTheNextGoesAtOnce()
		{
			Assert.IsTrue(_throttle.Offer("bot:1", "a"));
			Wait(1500);
			Assert.IsTrue(_throttle.Offer("bot:1", "b"));

			// keys with nothing kept are let go of
			Wait(1000);
			CollectionAssert.IsEmpty(_throttle.Due());
			Assert.AreEqual(0, _throttle.Count);
			Assert.IsTrue(_throttle.Offer("bot:1", "c"));
		}

		[Test]
		public void ForgetDropsWhatIsKept()
		{
			Assert.IsTrue(_throttle.Offer("bot:1", "a"));
			Wait(100);
			Assert.IsFalse(_throttle.Offer("bot:1", "b"));
			_throttle.Forget("bot:1");
			Wait(1000);
			CollectionAssert.IsEmpty(_throttle.Due());
			Assert.IsTrue(_throttle.Offer("bot:1", "c"));
		}
	}
}
