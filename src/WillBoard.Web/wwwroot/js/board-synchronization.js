const synchronizationBoardConfigurationKey = 'synchronization-board';
const synchronizationThreadConfigurationKey = 'synchronization-thread';

const originalTitle = document.title;
let synchronizationEnabled = false;
let synchronizationUpdateNumber = 0;

let synchronizationBoardConfiguration = {
  availability: true
};

let synchronizationThreadConfiguration = {
  availability: true
};

if (localStorage.getItem(synchronizationBoardConfigurationKey) == null) {
  localStorage.setItem(synchronizationBoardConfigurationKey, JSON.stringify(synchronizationBoardConfiguration));
}
else {
  synchronizationBoardConfiguration = JSON.parse(localStorage.getItem(synchronizationBoardConfigurationKey));
}

if (localStorage.getItem(synchronizationThreadConfigurationKey) == null) {
  localStorage.setItem(synchronizationThreadConfigurationKey, JSON.stringify(synchronizationThreadConfiguration));
}
else {
  synchronizationThreadConfiguration = JSON.parse(localStorage.getItem(synchronizationThreadConfigurationKey));
}

function updateAvailabilitySynchronizationBoardConfiguration(event) {
  synchronizationBoardConfiguration.availability = event.target.checked;
  localStorage.setItem(synchronizationBoardConfigurationKey, JSON.stringify(synchronizationBoardConfiguration));
}

function updateAvailabilitySynchronizationThreadConfiguration(event) {
  synchronizationThreadConfiguration.availability = event.target.checked;
  localStorage.setItem(synchronizationThreadConfigurationKey, JSON.stringify(synchronizationThreadConfiguration));
}

document.addEventListener('DOMContentLoaded', function (event) {
  document.querySelector('aside .settings').appendChild(createCheckboxSettingElement('Synchronize board', synchronizationBoardConfiguration.availability, 'change', updateAvailabilitySynchronizationBoardConfiguration));
  document.querySelector('aside .settings').appendChild(createCheckboxSettingElement('Synchronize thread', synchronizationThreadConfiguration.availability, 'change', updateAvailabilitySynchronizationThreadConfiguration));

  if (viewConfiguration.boardSynchronization === false) {
    return;
  }

  if (viewConfiguration.boardViewType === boardViewType.classicBoard) {
    synchronizationEnabled = boardConfiguration.synchronizationBoard === true && synchronizationBoardConfiguration.availability === true;
  }

  if (viewConfiguration.boardViewType === boardViewType.classicThread) {
    synchronizationEnabled = boardConfiguration.synchronizationThread === true && synchronizationThreadConfiguration.availability === true;
  }

  if (synchronizationEnabled === false) {
    return;
  }

  document.addEventListener('visibilitychange', resetTitle, false);

  synchronize();
});

function synchronize() {
  let path = getApiSynchronizationPath(boardConfiguration.boardId);
  let eventSource = new EventSource(path);

  eventSource.addEventListener('open', handleOpenSynchronizationEvent);
  eventSource.addEventListener('close', handleCloseSynchronizationEvent);
  eventSource.addEventListener('error', handleErrorSynchronizationEvent);

  eventSource.addEventListener('heartbeat', handleHeartbeatSynchronizationEvent);
  eventSource.addEventListener('create', handleCreateSynchronizationEventAsync);
  eventSource.addEventListener('update', handleUpdateSynchronizationEventAsync);
  eventSource.addEventListener('delete', handleDeleteSynchronizationEventAsync);
}

function handleOpenSynchronizationEvent(event) {
  console.debug('Handled "open" synchronization event.', event);

  let synchronizationLabelElement = document.querySelector('body > nav > aside > label[for=synchronization]');
  if (synchronizationLabelElement != null) {
    synchronizationLabelElement.classList.add('synchronized');
  }

  let synchronizationStatusElement = document.querySelector('aside .synchronization p');
  if (synchronizationStatusElement != null) {
    synchronizationStatusElement.textContent = 'Connected';
  }
}

function handleCloseSynchronizationEvent(event) {
  console.warn('Handled "close" synchronization event', event);

  synchronizationEnabled = false;

  let synchronizationLabelElement = document.querySelector('body > nav > aside > label[for=synchronization]');
  if (synchronizationLabelElement != null) {
    synchronizationLabelElement.classList.remove('synchronized');
  }

  let synchronizationStatusElement = document.querySelector('aside .synchronization p');
  if (synchronizationStatusElement != null) {
    synchronizationStatusElement.textContent = 'Closed';
  }

  event.target.close();
}

function handleErrorSynchronizationEvent(event) {
  console.error('Handled "error" synchronization event', event);

  synchronizationEnabled = false;

  let synchronizationLabelElement = document.querySelector('body > nav > aside > label[for=synchronization]');
  if (synchronizationLabelElement != null) {
    synchronizationLabelElement.classList.remove('synchronized');
  }

  let synchronizationStatusElement = document.querySelector('aside .synchronization p');
  if (synchronizationStatusElement != null) {
    synchronizationStatusElement.textContent = 'Error';
  }

  event.target.close();
}

function handleHeartbeatSynchronizationEvent(event) {
  console.debug('Handled "heartbeat" synchronization event.', event);

  let beforeEvent = new CustomEvent('before-heartbeat-synchronization-event', {
    detail: event
  });
  window.dispatchEvent(beforeEvent);

  let data = JSON.parse(event.data, customReviver);

  if (boardConfiguration.onlineCounterAvailability === true) {
    let onlineSpanElement = document.querySelector('body > nav > span.online-counter');

    if (onlineSpanElement != null) {
      onlineSpanElement.textContent = `${data.online} online`;
    }
  }

  let afterEvent = new CustomEvent('after-heartbeat-synchronization-event', {
    detail: data
  });
  window.dispatchEvent(afterEvent);
}

async function handleCreateSynchronizationEventAsync(event) {
  console.debug('Handled "create" synchronization event', event);

  let beforeEvent = new CustomEvent('before-create-synchronization-event', {
    detail: event
  });
  window.dispatchEvent(beforeEvent);

  let post = JSON.parse(event.data, customReviver);

  if (viewConfiguration.boardViewType === boardViewType.classicThread) {
    if (post.threadId != null) {
      let threadArticleElement = document.querySelector(`main article.thread[data-boardid='${post.boardId}'][data-threadid='${post.threadId}']`);
      if (threadArticleElement != null) {
        let createdPostElement = createPostSectionElement(post);
        createdPostElement.setAttribute('id', post.postId);

        threadArticleElement.appendChild(createdPostElement);

        let repliesQuantity = parseInt(threadArticleElement.getAttribute('data-reply-count'));
        threadArticleElement.setAttribute('data-reply-count', repliesQuantity + 1);

        let threadReplyCountSpanElement = threadArticleElement.querySelector('.reply-count');
        threadReplyCountSpanElement.textContent = repliesQuantity + 1;

        incrementTitle();
      }
    }
  }

  if (viewConfiguration.boardViewType === boardViewType.classicBoard) {
    if (post.threadId == null) {
      let threadArticleElement = createThreadArticleElement(post, []);
      document.querySelector('main').insertBefore(threadArticleElement, document.querySelector('main article.thread:not([data-pinned])'));

      incrementTitle();
    }
    else {
      let threadArticleElement = document.querySelector(`main article.thread[data-boardid='${post.boardId}'][data-threadid='${post.threadId}']`);
      if (threadArticleElement != null) {
        let repliesQuantity = parseInt(threadArticleElement.getAttribute('data-reply-count'));
        threadArticleElement.setAttribute('data-reply-count', repliesQuantity + 1);

        let threadReplyCountSpanElement = threadArticleElement.querySelector('.reply-count');
        threadReplyCountSpanElement.textContent = repliesQuantity + 1;

        let replySectionElement = createPostSectionElement(post);

        threadArticleElement.appendChild(replySectionElement);

        if (threadArticleElement.getAttribute('data-replies-expanded') !== 'true') {
          let pinnedAttribute = threadArticleElement.getAttribute('data-pinned');
          let previewMaximum = pinnedAttribute === 'true' ? boardConfiguration.threadPinReplyPreviewMaximum : boardConfiguration.threadReplyPreviewMaximum;

          let replySectionElementCollection = threadArticleElement.querySelectorAll('section.reply');
          for (let ri = 0; ri < replySectionElementCollection.length - previewMaximum; ri++) {
            replySectionElementCollection[ri].remove();
          }
        }

        if (post.sage === false) {
          if (threadArticleElement.previousElementSibling != null) {
            let pinnedAttribute = threadArticleElement.getAttribute('data-pinned');
            if (pinnedAttribute === 'true') {
              document.querySelector('main').insertBefore(threadArticleElement, document.querySelector('main article.thread'));
            }
            else {
              document.querySelector('main').insertBefore(threadArticleElement, document.querySelector('main article.thread:not([data-pinned])'));
            }
          }
        }

        addOrUpdateOmittedRepliesDivElement(threadArticleElement);
        addOrUpdateLastRepliesAnchorElement(threadArticleElement);

        incrementTitle();
      }
      else {
        if (post.sage === false) {
          let thread = await getPostAsync(post.boardId, post.threadId);
          if (thread != null) {
            let previewMaximum = thread.pin === true ? boardConfiguration.threadPinReplyPreviewMaximum : boardConfiguration.threadReplyPreviewMaximum;

            let replyCollection = previewMaximum > 0 ? await getRepliesAsync(post.boardId, post.threadId, previewMaximum) : [];

            let existingThreadArticleElement = document.querySelector(`main article.thread[data-boardid='${post.boardId}'][data-threadid='${post.threadId}']`);
            if (existingThreadArticleElement != null) {
              existingThreadArticleElement.remove();
            }

            let threadArticleElement = createThreadArticleElement(thread, replyCollection);

            document.querySelector('main').insertBefore(threadArticleElement, document.querySelector('main article.thread:not([data-pinned])'));
          }

          incrementTitle();
        }
      }
    }
  }

  let afterEvent = new CustomEvent('after-create-synchronization-event', {
    detail: post
  });
  window.dispatchEvent(afterEvent);
}

async function handleUpdateSynchronizationEventAsync(event) {
  console.debug('Handled "update" synchronization event', event);

  let beforeEvent = new CustomEvent('before-update-synchronization-event', {
    detail: event
  });
  window.dispatchEvent(beforeEvent);

  let data = JSON.parse(event.data, customReviver);

  let afterEvent = new CustomEvent('after-update-synchronization-event', {
    detail: data
  });
  window.dispatchEvent(afterEvent);
}

async function handleDeleteSynchronizationEventAsync(event) {
  console.debug('Handled "delete" synchronization event', event);

  let beforeEvent = new CustomEvent('before-delete-synchronization-event', {
    detail: event
  });
  window.dispatchEvent(beforeEvent);

  let data = JSON.parse(event.data, customReviver);

  if (data.threadId == null) {
    let threadArticleElement = document.querySelector(`article.thread[data-boardid='${data.boardId}'][data-threadid='${data.postId}']`);
    if (threadArticleElement != null) {
      threadArticleElement.remove();
    }
  }
  else {
    let threadArticleElement = document.querySelector(`article.thread[data-boardid='${data.boardId}'][data-threadid='${data.threadId}']`);
    if (threadArticleElement != null) {
      let repliesQuantity = parseInt(threadArticleElement.getAttribute('data-reply-count'));
      threadArticleElement.setAttribute('data-reply-count', repliesQuantity - 1);

      let threadReplyCountSpanElement = threadArticleElement.querySelector('.reply-count');
      threadReplyCountSpanElement.textContent = repliesQuantity - 1;

      let pinnedAttribute = threadArticleElement.getAttribute('data-pinned');

      let replySectionElement = threadArticleElement.querySelector(`section.reply[data-postid='${data.postId}']`);
      if (replySectionElement != null) {
        replySectionElement.remove();

        if (threadArticleElement.getAttribute('data-replies-expanded') !== 'true' && viewConfiguration.boardViewType === boardViewType.classicBoard) {
          let previewMaximum = pinnedAttribute === 'true' ? boardConfiguration.threadPinReplyPreviewMaximum : boardConfiguration.threadReplyPreviewMaximum;

          let replyCollection = previewMaximum > 0 ? await getRepliesAsync(data.boardId, data.threadId, previewMaximum) : [];

          if (replyCollection != null && threadArticleElement.getAttribute('data-replies-expanded') !== 'true') {
            let replySectionElementCollection = threadArticleElement.querySelectorAll('section.reply');
            for (let currentReplySectionElement of replySectionElementCollection) {
              currentReplySectionElement.remove();
            }

            for (let reply of replyCollection) {
              threadArticleElement.appendChild(createPostSectionElement(reply));
            }
          }
        }
      }

      if (viewConfiguration.boardViewType === boardViewType.classicBoard) {
        addOrUpdateOmittedRepliesDivElement(threadArticleElement);
        addOrUpdateLastRepliesAnchorElement(threadArticleElement);
      }
    }
  }

  let afterEvent = new CustomEvent('after-delete-synchronization-event', {
    detail: data
  });
  window.dispatchEvent(afterEvent);
}

function resetTitle() {
  if (document.hidden === false) {
    synchronizationUpdateNumber = 0;
    document.title = originalTitle;
  }
}

function incrementTitle() {
  if (document.hidden === true) {
    if (viewConfiguration.boardViewType === boardViewType.classicBoard) {
      document.title = `(*) ${originalTitle}`;
    }

    if (viewConfiguration.boardViewType === boardViewType.classicThread) {
      synchronizationUpdateNumber++;
      document.title = `(${synchronizationUpdateNumber}) ${originalTitle}`;
    }
  }
}
