const watcherStatus = {
  none: 0,
  error: 1,
  new: 2
};

const watcherConfigurationKey = 'watcher';

let watcherConfiguration = {
  threadCollection: []
};

if (localStorage.getItem(watcherConfigurationKey) == null) {
  localStorage.setItem(watcherConfigurationKey, JSON.stringify(watcherConfiguration));
}
else {
  watcherConfiguration = JSON.parse(localStorage.getItem(watcherConfigurationKey));
}

document.addEventListener('DOMContentLoaded', function (event) {
  if (viewConfiguration.boardViewType === boardViewType.classicThread) {
    let threadElement = document.querySelector('body > main > article.thread[data-boardid][data-threadid]');
    let boardId = threadElement.getAttribute('data-boardid');
    let threadId = threadElement.getAttribute('data-threadid');
    let index = watcherConfiguration.threadCollection.findIndex(t => t.boardId === boardId && t.threadId === threadId);
    if (index > -1) {
      watcherConfiguration.threadCollection[index].status = watcherStatus.none;
      updateWatcherStorage();
    }
  }

  let watcherUlElement = document.querySelector('body > nav > aside > section.watcher > ul');
  for (let thread of watcherConfiguration.threadCollection) {
    let watcherLiElement = createWatcherLiElement(thread);
    watcherUlElement.appendChild(watcherLiElement);
  }

  if (viewConfiguration.boardViewType === boardViewType.classicBoard || viewConfiguration.boardViewType === boardViewType.classicThread || viewConfiguration.boardViewType === boardViewType.search) {
    let threadArticleElementCollection = document.querySelectorAll('body > main > article.thread');
    for (let threadArticleElement of threadArticleElementCollection) {
      addWatcherOptionAnchorElement(threadArticleElement);
    }

    window.addEventListener('after-create-thread-article-element-event', function (event) {
      let postArticleElement = event.detail.element;
      addWatcherOptionAnchorElement(postArticleElement);
    }, false);
  }
});

function addLocalStorageWatcherItem(watcherItem) {
  watcherConfiguration.threadCollection.push(watcherItem);
  localStorage.setItem(watcherConfigurationKey, JSON.stringify(watcherConfiguration));
}

function removeLocalStorageWatcherIndex(index) {
  watcherConfiguration.threadCollection.splice(index, 1);
  localStorage.setItem(watcherConfigurationKey, JSON.stringify(watcherConfiguration));
}

function updateWatcherStorage() {
  localStorage.setItem(watcherConfigurationKey, JSON.stringify(watcherConfiguration));
}

function addWatcherOptionAnchorElement(threadArticleElement) {
  let threadSectionElement = threadArticleElement.querySelector('section.thread');
  if (threadSectionElement == null) {
    return;
  }

  let boardId = threadArticleElement.getAttribute('data-boardid');
  let threadId = threadArticleElement.getAttribute('data-threadid');
  let optionsAsideElement = threadSectionElement.querySelector('aside.options');

  let optionAnchorElement = document.createElement('a');
  optionAnchorElement.classList.add('watcher');
  if (watcherConfiguration.threadCollection.findIndex(t => t.boardId === boardId && t.threadId === threadId) === -1) {
    updateWatcherOptionAnchorElement(optionAnchorElement, false);
  }
  else {
    updateWatcherOptionAnchorElement(optionAnchorElement, true);
  }
  optionsAsideElement.appendChild(optionAnchorElement);
}

function updateWatcherOptionAnchorElement(optionAnchorElement, status) {
  if (status === true) {
    optionAnchorElement.textContent = localization.unwatch;
    optionAnchorElement.removeEventListener('click', watchWatcherItem);
    optionAnchorElement.addEventListener('click', unwatchWatcherItem);
  }
  else {
    optionAnchorElement.textContent = localization.watch;
    optionAnchorElement.removeEventListener('click', unwatchWatcherItem);
    optionAnchorElement.addEventListener('click', watchWatcherItem);
  }
}

function watchWatcherItem(event) {
  event.preventDefault();

  let optionAnchorElement = event.currentTarget;
  let threadArticleElement = optionAnchorElement.closest('article.thread[data-boardid][data-threadid]');

  let boardId = threadArticleElement.getAttribute('data-boardid');
  let threadId = threadArticleElement.getAttribute('data-threadid');

  let index = watcherConfiguration.threadCollection.findIndex(t => t.boardId === boardId && t.threadId === threadId);
  if (index === -1) {
    let thread = { boardId: boardId, threadId: threadId, replyCount: null, title: '', status: watcherStatus.none };

    addWatcherItemLiElement(thread);
    updateWatcherOptionAnchorElement(optionAnchorElement, true);
    addLocalStorageWatcherItem(thread);

    updateWatcher(thread);
  }
}

function unwatchWatcherItem(event) {
  event.preventDefault();

  let optionAnchorElement = event.currentTarget;
  let threadArticleElement = optionAnchorElement.closest('article.thread[data-boardid][data-threadid]');

  let boardId = threadArticleElement.getAttribute('data-boardid');
  let threadId = threadArticleElement.getAttribute('data-threadid');

  let index = watcherConfiguration.threadCollection.findIndex(t => t.boardId === boardId && t.threadId === threadId);
  if (index > -1) {
    removeWatcherItemLiElement(watcherConfiguration.threadCollection[index]);

    let optionAnchorElement = document.querySelector(`body > main > article.thread[data-boardid='${boardId}'][data-threadid='${threadId}'] aside.options a.watcher`);
    if (optionAnchorElement != null) {
      updateWatcherOptionAnchorElement(optionAnchorElement, false);
    }

    removeLocalStorageWatcherIndex(index);
  }
}

function createWatcherLiElement(thread) {
  let liElement = document.createElement('li');
  liElement.setAttribute('data-boardid', thread.boardId);
  liElement.setAttribute('data-threadid', thread.threadId);

  let boardIdElement = document.createElement('a');
  boardIdElement.setAttribute('href', getBoardClassicPath(thread.boardId));
  boardIdElement.textContent = thread.boardId;
  liElement.appendChild(boardIdElement);

  let threadIdElement = document.createElement('a');
  threadIdElement.setAttribute('href', getBoardClassicThreadPath(thread.boardId, thread.threadId));
  threadIdElement.textContent = thread.threadId;
  liElement.appendChild(threadIdElement);

  let titleElement = document.createElement('input');
  titleElement.setAttribute('type', 'text');
  titleElement.value = thread.title;
  titleElement.addEventListener('change', updateWatcherItemTitle);
  liElement.appendChild(titleElement);

  let replyCountSpanElement = document.createElement('span');
  replyCountSpanElement.textContent = thread.replyCount;
  updateWatcherItemSpanElement(replyCountSpanElement, thread.status);
  liElement.appendChild(replyCountSpanElement);

  let refreshElement = document.createElement('a');
  refreshElement.classList.add('icon');
  refreshElement.textContent = '\uE777';
  refreshElement.addEventListener('click', updateWatcherItemAction);
  liElement.appendChild(refreshElement);

  let removeElement = document.createElement('a');
  removeElement.classList.add('icon');
  removeElement.textContent = '\uE738';
  removeElement.addEventListener('click', removeWatcherItem);
  liElement.appendChild(removeElement);

  return liElement;
}

function addWatcherItemLiElement(watcherItem) {
  let ulElement = document.querySelector('body > nav > aside > section.watcher > ul');
  let liElement = createWatcherLiElement(watcherItem);
  ulElement.appendChild(liElement);
}

function removeWatcherItemLiElement(watcherItem) {
  let liElement = document.querySelector(`nav > aside > section.watcher > ul > li[data-boardid='${watcherItem.boardId}'][data-threadid='${watcherItem.threadId}']`);
  if (liElement != null) {
    liElement.remove();
  }
}

function removeWatcherItem(event) {
  event.preventDefault();

  let removeElement = event.currentTarget;
  let liElement = removeElement.closest('li[data-boardid][data-threadid]');

  let boardId = liElement.getAttribute('data-boardid');
  let threadId = liElement.getAttribute('data-threadid');

  let index = watcherConfiguration.threadCollection.findIndex(t => t.boardId === boardId && t.threadId === threadId);
  if (index > -1) {
    removeWatcherItemLiElement(watcherConfiguration.threadCollection[index]);

    let optionElement = document.querySelector(`body > main > article.thread[data-boardid='${boardId}'][data-threadid='${threadId}'] aside.options a.watcher`);
    if (optionElement != null) {
      updateWatcherOptionAnchorElement(optionElement, false);
    }

    removeLocalStorageWatcherIndex(index);
  }
}

async function updateWatcherItemAction(event) {
  event.preventDefault();

  let refreshElement = event.currentTarget;
  let liElement = refreshElement.closest('li[data-boardid][data-threadid]');

  let boardId = liElement.getAttribute('data-boardid');
  let threadId = liElement.getAttribute('data-threadid');

  let index = watcherConfiguration.threadCollection.findIndex(t => t.boardId === boardId && t.threadId === threadId);
  if (index > -1) {
    await updateWatcher(watcherConfiguration.threadCollection[index]);
  }
}

async function updateWatcherItemTitle(event) {
  let titleInputElement = event.currentTarget;
  let title = titleInputElement.value;
  let liElement = titleInputElement.closest('li[data-boardid][data-threadid]');

  let boardId = liElement.getAttribute('data-boardid');
  let threadId = liElement.getAttribute('data-threadid');

  let index = watcherConfiguration.threadCollection.findIndex(t => t.boardId === boardId && t.threadId === threadId);
  if (index > -1) {
    watcherConfiguration.threadCollection[index].title = title;
    updateWatcherStorage();
  }
}

async function updateWatcherItemSpanElement(spanElement, status) {
  switch (status) {
    case watcherStatus.none:
      if (spanElement.classList.contains('error') === true) {
        spanElement.classList.remove('error');
      }
      if (spanElement.classList.contains('new') === true) {
        spanElement.classList.remove('new');
      }
      break;
    case watcherStatus.error:
      if (spanElement.classList.contains('new') === true) {
        spanElement.classList.remove('new');
      }
      if (spanElement.classList.contains('error') === false) {
        spanElement.classList.add('error');
      }
      break;
    case watcherStatus.new:
      if (spanElement.classList.contains('error') === true) {
        spanElement.classList.remove('error');
      }
      if (spanElement.classList.contains('new') === false) {
        spanElement.classList.add('new');
      }
      break;
  }
}

async function updateWatcher(thread) {
  let post = await getPostAsync(thread.boardId, thread.threadId);
  let replyCount = post == null ? null : post.replyCount;

  let liElement = document.querySelector(`nav > aside > section.watcher > ul > li[data-boardid='${thread.boardId}'][data-threadid='${thread.threadId}']`);

  if (liElement == null) {
    return;
  }

  let replyCountSpanElement = liElement.querySelector('span');

  if (thread.replyCount == null) {
    thread.replyCount = replyCount;
  }

  if (replyCount == null) {
    thread.status = watcherStatus.error;
  }
  else if (replyCount > thread.replyCount) {
    thread.status = watcherStatus.new;
    thread.replyCount = replyCount;
  }
  else {
    thread.status = watcherStatus.none;
    thread.replyCount = replyCount;
  }

  updateWatcherItemSpanElement(replyCountSpanElement, thread.status);
  replyCountSpanElement.textContent = thread.replyCount;

  updateWatcherStorage();
}
