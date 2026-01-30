using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using Xunit;

namespace ZL.ParamEditor.Tests
{
    public class GridParameterEditorTests
    {
        private static object InvokeCreateBindingList(object data, Type itemType)
        {
            // Skip tests on non-Windows hosts where the main assembly may not be available
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return null;

            var asm = Assembly.Load("ZL.ParamEditor");
            var type = asm.GetType("ZL.ParamEditor.GridParameterEditor");
            var method = type.GetMethod("CreateBindingList", BindingFlags.NonPublic | BindingFlags.Static);
            return method.Invoke(null, new[] { data, itemType });
        }

        [Fact]
        public void CreateBindingList_ReturnsExistingIBindingList()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) return;

            var orig = new BindingList<int> { 1, 2, 3 };
            var result = InvokeCreateBindingList(orig, typeof(int));
            Assert.Same(orig, result);
        }

        [Fact]
        public void CreateBindingList_ReturnsBindingListOfT_ForIListAndItemType()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) return;

            var list = new List<string> { "a", "b" };
            var result = InvokeCreateBindingList(list, typeof(string));
            Assert.IsType(typeof(BindingList<string>), result);
            var typed = (IList)result;
            Assert.Equal(list.Count, typed.Count);
            Assert.Equal("a", typed[0]);
        }

        [Fact]
        public void CreateBindingList_AddingToReturnedBindingList_ReflectsInOriginalList()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) return;

            var list = new List<string> { "x", "y" };
            var result = InvokeCreateBindingList(list, typeof(string));
            Assert.IsType(typeof(BindingList<string>), result);
            var typed = (IList)result;

            // Add a new item to the binding list and ensure original list is updated (BindingList<T> wraps the original list)
            typed.Add("z");

            Assert.Contains("z", list);
            Assert.Equal(list.Count, typed.Count);
        }

        [Fact]
        public void CreateBindingList_FallbacksToObjectBindingList_ForNonIListEnumerable()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) return;

            var enumerable = Enumerable.Range(1, 3).Select(i => (object)i);
            var result = InvokeCreateBindingList(enumerable, typeof(int));
            Assert.IsType(typeof(BindingList<object>), result);
            var typed = (IList)result;
            Assert.Equal(3, typed.Count);
        }
    }
}
