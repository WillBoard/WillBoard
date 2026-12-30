const postMentionCache = {};

document.addEventListener('DOMContentLoaded', function (event) {
  let mentionAnchorElementCollection = document.querySelectorAll('a.outcoming-post-mention[href][data-boardid][data-postid], a.incoming-post-mention[href][data-boardid][data-postid]');
  for (let mentionAnchorElement of mentionAnchorElementCollection) {
    mentionAnchorElement.addEventListener('mouseenter', showPostMentionAsync);
  }

  window.addEventListener('after-create-post-section-element-event', function (event) {
    let post = event.detail.post;
    let postSectionElement = event.detail.element;

    let mentionAnchorElementCollection = postSectionElement.querySelectorAll('a.outcoming-post-mention[href][data-boardid][data-postid], a.incoming-post-mention[href][data-boardid][data-postid]');
    for (let mentionAnchorElement of mentionAnchorElementCollection) {
      mentionAnchorElement.addEventListener('mouseenter', showPostMentionAsync);
    }

    for (let incomingPostMention of post.incomingPostMentionCollection) {
      addSelfIncomingPostMentionAnchorElement(incomingPostMention.outcomingBoardId, incomingPostMention.outcomingThreadId, incomingPostMention.outcomingPostId, incomingPostMention.incomingBoardId, incomingPostMention.incomingThreadId, incomingPostMention.incomingPostId, postSectionElement);
    }
  }, false);

  window.addEventListener('after-create-synchronization-event', function (event) {
    let post = event.detail;
    postMentionCache[`${post.boardId}-${post.postId}`] = post;
    for (let outcomingPostMention of post.outcomingPostMentionCollection) {
      addIncomingPostMentionAnchorElement(outcomingPostMention.outcomingBoardId, outcomingPostMention.outcomingThreadId, outcomingPostMention.outcomingPostId, outcomingPostMention.incomingBoardId, outcomingPostMention.incomingThreadId, outcomingPostMention.incomingPostId);
    }

    for (let incomingPostMention of post.incomingPostMentionCollection) {
      activateOutcomingPostMention(incomingPostMention.incomingBoardId, incomingPostMention.incomingThreadId, incomingPostMention.incomingPostId);
    }
  }, false);

  window.addEventListener('after-delete-synchronization-event', function (event) {
    let data = event.detail;

    deactivateOutcomingPostMention(data.boardId, data.postId);
    removeIncomingPostMentionAnchorElement(data.boardId, data.postId);
  }, false);
});

async function showPostMentionAsync(event) {
  let postMentionAnchorElement = event.currentTarget;
  let boardId = postMentionAnchorElement.getAttribute('data-boardid');
  let postId = postMentionAnchorElement.getAttribute('data-postid');
  let postSectionElement = document.querySelector(`section[data-boardid="${boardId}"][data-postid="${postId}"]`);

  if (postSectionElement == null) {
    let postMention = postMentionCache[`${boardId}-${postId}`];

    if (postMention == null) {
      postMentionAnchorElement.style.cursor = 'wait';
      let post = await getPostAsync(boardId, postId);
      postMentionAnchorElement.style.cursor = null;

      if (post == null) {
        return;
      }

      postMention = post;
      postMentionCache[`${boardId}-${postId}`] = post;
    }

    if (postMentionAnchorElement.matches(':hover') === true) {
      let postSectionElement = createPostSectionElement(postMention);

      let postMentionDivElement = document.createElement('div');
      postMentionDivElement.classList.add('post-mention');
      postMentionDivElement.style.left = `${postMentionAnchorElement.getBoundingClientRect().left + window.scrollX + postMentionAnchorElement.getBoundingClientRect().width + 10}px`;
      postMentionDivElement.style.top = `${postMentionAnchorElement.getBoundingClientRect().top + window.scrollY}px`;
      postMentionDivElement.appendChild(postSectionElement);

      let handlePostMention = function (event) {
        if (event.target !== postMentionAnchorElement) {
          postMentionDivElement.remove();
          document.removeEventListener('mousemove', handlePostMention);
        }
        else {
          postMentionDivElement.style.left = `${event.pageX + 15}px`;
          postMentionDivElement.style.top = `${event.pageY - 15}px`;
        }
      };
      document.addEventListener('mousemove', handlePostMention);

      document.body.appendChild(postMentionDivElement);
    }
  }
  else {
    let boundingClientRect = postSectionElement.getBoundingClientRect();

    let viewportHeight = window.innerHeight || document.documentElement.clientHeight;
    let viewportWidth = window.innerWidth || document.documentElement.clientWidth;

    let isVerticallyVisible = boundingClientRect.top >= 40 && boundingClientRect.bottom <= viewportHeight;
    let isHorizontallyVisible = boundingClientRect.left >= 0 && boundingClientRect.right <= viewportWidth;

    if (isVerticallyVisible === true && isHorizontallyVisible === true) {
      postSectionElement.classList.add('hover');

      let handlePostMentionHover = function (event) {
        if (event.target !== postMentionAnchorElement) {
          postSectionElement.classList.remove('hover');
          document.removeEventListener('mousemove', handlePostMentionHover);
        }
      };
      document.addEventListener('mousemove', handlePostMentionHover);
    }
    else {
      let postMentionDivElement = document.createElement('div');
      postMentionDivElement.classList.add('post-mention');
      postMentionDivElement.style.left = `${postMentionAnchorElement.getBoundingClientRect().left + window.scrollX + postMentionAnchorElement.getBoundingClientRect().width + 10}px`;
      postMentionDivElement.style.top = `${postMentionAnchorElement.getBoundingClientRect().top + window.scrollY}px`;
      postMentionDivElement.appendChild(postSectionElement.cloneNode(true));

      let handlePostMention = function (event) {
        if (event.target !== postMentionAnchorElement) {
          postMentionDivElement.remove();
          document.removeEventListener('mousemove', handlePostMention);
        }
        else {
          postMentionDivElement.style.left = `${event.pageX + 15}px`;
          postMentionDivElement.style.top = `${event.pageY - 15}px`;
        }
      };
      document.addEventListener('mousemove', handlePostMention);

      document.body.appendChild(postMentionDivElement);
    }
  }
}

function activateOutcomingPostMention(boardId, threadId, postId) {
  let inactiveOutcomingPostMentionAnchorElementCollection = document.querySelectorAll(`a.outcoming-post-mention[data-boardid="${boardId}"][data-postid="${postId}"]:not([href])`);
  for (let inactiveOutcomingPostMentionAnchorElement of inactiveOutcomingPostMentionAnchorElementCollection) {
    let path = getBoardClassicThreadPath(boardId, threadId);
    inactiveOutcomingPostMentionAnchorElement.setAttribute('href', `${path}#${postId}`);
    inactiveOutcomingPostMentionAnchorElement.addEventListener('mouseenter', showPostMentionAsync);
  }
}

function deactivateOutcomingPostMention(boardId, postId) {
  let activeOutcomingPostMentionAnchorElementCollection = document.querySelectorAll(`a.outcoming-post-mention[data-boardid="${boardId}"][data-postid="${postId}"][href]`);
  for (let activeOutcomingPostMentionAnchorElement of activeOutcomingPostMentionAnchorElementCollection) {
    activeOutcomingPostMentionAnchorElement.removeAttribute('href');
    activeOutcomingPostMentionAnchorElement.removeEventListener('mouseenter', showPostMentionAsync);
  }
}

function addIncomingPostMentionAnchorElement(outcomingBoardId, outcomingThreadId, outcomingPostId, incomingBoardId, incomingThreadId, incomingPostId) {
  let postSectionElement = document.querySelector(`section[data-boardid="${incomingBoardId}"][data-postid="${incomingPostId}"]`);

  if (postSectionElement == null) {
    return;
  }

  if (viewConfiguration.boardViewType === boardViewType.classicBoard && postSectionElement.classList.contains('thread') === true) {
    return;
  }

  let existingIncomingPostMentionAnchorElement = postSectionElement.querySelector(`a.incoming-post-mention[data-boardid="${outcomingBoardId}"][data-postid="${outcomingPostId}"]`);
  if (existingIncomingPostMentionAnchorElement != null) {
    return;
  }

  let informationDivElement = postSectionElement.querySelector('.info');
  let incomingPostMentionAnchorElement = createIncomingPostMentionAnchorElement(outcomingBoardId, outcomingThreadId, outcomingPostId);

  informationDivElement.appendChild(incomingPostMentionAnchorElement);
}

function addSelfIncomingPostMentionAnchorElement(outcomingBoardId, outcomingThreadId, outcomingPostId, incomingBoardId, incomingThreadId, incomingPostId, postSectionElement) {
  if (postSectionElement == null) {
    return;
  }

  if (viewConfiguration.boardViewType === boardViewType.classicBoard && postSectionElement.classList.contains('thread') === true) {
    return;
  }

  let boardId = postSectionElement.getAttribute('data-boardid');
  let postId = parseInt(postSectionElement.getAttribute('data-postid'));
  if (boardId !== incomingBoardId || postId !== incomingPostId) {
    return;
  }

  let existingIncomingPostMentionAnchorElement = postSectionElement.querySelector(`a.incoming-post-mention[data-boardid="${outcomingBoardId}"][data-postid="${outcomingPostId}"]`);
  if (existingIncomingPostMentionAnchorElement != null) {
    return;
  }

  let informationDivElement = postSectionElement.querySelector('.info');
  let incomingPostMentionAnchorElement = createIncomingPostMentionAnchorElement(outcomingBoardId, outcomingThreadId, outcomingPostId);

  informationDivElement.appendChild(incomingPostMentionAnchorElement);
}

function createIncomingPostMentionAnchorElement(boardId, threadId, postId) {
  let incomingPostMentionAnchorElement = document.createElement('a');
  incomingPostMentionAnchorElement.classList.add('incoming-post-mention');
  incomingPostMentionAnchorElement.setAttribute('data-boardid', boardId);
  incomingPostMentionAnchorElement.setAttribute('data-postid', postId);

  let path = getBoardClassicThreadPath(boardId, threadId ?? postId);
  incomingPostMentionAnchorElement.setAttribute('href', `${path}#${postId}`);
  incomingPostMentionAnchorElement.innerText = `>>${postId}`;

  incomingPostMentionAnchorElement.addEventListener('mouseenter', showPostMentionAsync);

  return incomingPostMentionAnchorElement;
}

function removeIncomingPostMentionAnchorElement(boardId, postId) {
  let incomingPostMentionAnchorElementCollection = document.querySelectorAll(`a.incoming-post-mention[data-boardid="${boardId}"][data-postid="${postId}"]`);
  for (let incomingPostMentionAnchorElement of incomingPostMentionAnchorElementCollection) {
    incomingPostMentionAnchorElement.remove();
  }
}
