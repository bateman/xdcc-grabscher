//
//  Throttle.cs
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
using System.Collections.Generic;

namespace XG.Plugin.Webserver.V1
{
	/// <summary>
	/// At most one item per key and interval: the first goes at once, a later one within the
	/// interval is kept, replacing the one kept before, until Due hands it out. So the last
	/// item of a key always goes, and the ones in between are dropped.
	/// </summary>
	public class Throttle<T>
	{
		class Entry
		{
			public DateTime LastSent;
			public bool HasPending;
			public T Pending;
		}

		readonly TimeSpan _interval;
		readonly Func<DateTime> _now;
		readonly Dictionary<string, Entry> _entries = new Dictionary<string, Entry>();
		readonly object _lock = new object();

		public Throttle(TimeSpan aInterval, Func<DateTime> aNow)
		{
			_interval = aInterval;
			_now = aNow;
		}

		/// <returns>true if the item is to be sent now, false if it is kept for Due</returns>
		public bool Offer(string aKey, T aItem)
		{
			lock (_lock)
			{
				var now = _now();
				Entry entry;
				if (!_entries.TryGetValue(aKey, out entry))
				{
					_entries[aKey] = new Entry { LastSent = now };
					return true;
				}
				if (now - entry.LastSent >= _interval)
				{
					entry.LastSent = now;
					entry.HasPending = false;
					entry.Pending = default(T);
					return true;
				}
				entry.Pending = aItem;
				entry.HasPending = true;
				return false;
			}
		}

		/// <summary>
		/// The kept items whose interval is over, to be sent now.
		/// </summary>
		public List<T> Due()
		{
			lock (_lock)
			{
				var now = _now();
				var due = new List<T>();
				var idle = new List<string>();
				foreach (var pair in _entries)
				{
					var entry = pair.Value;
					if (now - entry.LastSent < _interval)
					{
						continue;
					}
					if (entry.HasPending)
					{
						due.Add(entry.Pending);
						entry.LastSent = now;
						entry.HasPending = false;
						entry.Pending = default(T);
					}
					else
					{
						// nothing kept and the interval over: the next item goes at once anyway
						idle.Add(pair.Key);
					}
				}
				foreach (string key in idle)
				{
					_entries.Remove(key);
				}
				return due;
			}
		}

		/// <summary>
		/// Drops what is kept for the key, e.g. because its object was removed.
		/// </summary>
		public void Forget(string aKey)
		{
			lock (_lock)
			{
				_entries.Remove(aKey);
			}
		}

		public int Count
		{
			get
			{
				lock (_lock)
				{
					return _entries.Count;
				}
			}
		}
	}
}
