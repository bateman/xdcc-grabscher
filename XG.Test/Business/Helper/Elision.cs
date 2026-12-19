//
//  Elision.cs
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

using NUnit.Framework;
using XG.Business.Helper;

namespace XG.Test.Business.Helper
{
	[TestFixture]
	public class ElisionTest
	{
		[Test]
		public void StripTest()
		{
			Assert.AreEqual("esorcista", Elision.Strip("lesorcista"));
			Assert.AreEqual("esorcista", Elision.Strip("L'Esorcista"));
			Assert.AreEqual("amore", Elision.Strip("dellamore"));
			Assert.AreEqual("altra", Elision.Strip("unaltra"));
			Assert.AreEqual("hotel", Elision.Strip("lhotel"));
			// can not be told from a joint, so it is only ever an alternative
			Assert.AreEqual("ago", Elision.Strip("lago"));

			Assert.IsNull(Elision.Strip("lei"));
			Assert.IsNull(Elision.Strip("ii"));
			Assert.IsNull(Elision.Strip("1977"));
			Assert.IsNull(Elision.Strip("borderland"));
			Assert.IsNull(Elision.Strip("its"));
			Assert.IsNull(Elision.Strip(""));
			Assert.IsNull(Elision.Strip(null));
		}

		[Test]
		public void StripAllTest()
		{
			Assert.AreEqual("esorcista ii eretico 1977", Elision.StripAll("lesorcista ii leretico 1977"));
			Assert.IsNull(Elision.StripAll("alice in borderland 3x"));
			Assert.IsNull(Elision.StripAll(""));
		}
	}
}
