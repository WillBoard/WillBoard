using System;

namespace WillBoard.Web.Services
{
    public class ViewModelManager
    {
        private object _layoutViewModel = null;
        private object _pageViewModel = null;

        public ViewModelManager()
        {
        }

        public T GetLayoutViewModel<T>() where T : class
        {
            var layoutViewModel = _layoutViewModel as T;

            if (layoutViewModel is null)
            {
                throw new InvalidOperationException($"LayoutViewModel is null or is not of type {typeof(T).Name}.");
            }

            return layoutViewModel;
        }

        public void SetLayoutViewModel<T>(T layoutViewModel) where T : class
        {
            _layoutViewModel = layoutViewModel;
        }

        public T GetPageViewModel<T>() where T : class
        {
            var pageViewModel = _pageViewModel as T;

            if (pageViewModel is null)
            {
                throw new InvalidOperationException($"PageViewModel is null or is not of type {typeof(T).Name}.");
            }

            return pageViewModel;
        }

        public void SetPageViewModel<T>(T pageViewModel) where T : class
        {
            _pageViewModel = pageViewModel;
        }
    }
}
