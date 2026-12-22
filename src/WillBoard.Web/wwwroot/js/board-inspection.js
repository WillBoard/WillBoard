const accountType = {
  user: 0,
  administrator: 1
};

const ipVersion = {
  none: 0,
  ipVersion4: 1,
  ipVersion6: 2
};

function getBoardClassicPath(boardId) {
  return `/board/${boardId}/inspection`;
}

function getBoardClassicThreadPath(boardId, threadId, last = 0) {
  if (last > 0) {
    return `/board/${boardId}/inspection/thread/${threadId}/${last}`;
  }

  return `/board/${boardId}/inspection/thread/${threadId}`;
}

function getApiPostsPath(boardId, postId) {
  return `/api/board/${boardId}/inspection/posts/${postId}`;
}

function getApiRepliesPath(boardId, threadId, last = 0) {
  if (last > 0) {
    return `/api/board/${boardId}/inspection/replies/${threadId}/${last}`;
  }

  return `/api/board/${boardId}/inspection/replies/${threadId}`;
}

function getApiSynchronizationPath(boardId) {
  return `/api/board/${boardId}/inspection/synchronization`;
}

document.addEventListener('DOMContentLoaded', function (event) {
  window.addEventListener('after-create-post-section-element-event', function (event) {
    let post = event.detail.post;
    let postSectionElement = event.detail.element;
    let informationDivElement = postSectionElement.querySelector('div.info');
    let optionsAsideElement = informationDivElement.querySelector('aside.options');

    let ipAnchorElement = document.createElement('a');
    ipAnchorElement.classList.add('ip');
    ipAnchorElement.setAttribute('title', post.userAgent);
    ipAnchorElement.setAttribute('href', `/board/${post.boardId}/administration/ip/${post.ipVersion}/${post.ipNumber}`);
    ipAnchorElement.textContent = `${ipNumberToIpAddressString(post.ipVersion, post.ipNumber)}`;
    optionsAsideElement.after(ipAnchorElement);

    let checkboxInputElement = document.createElement('input');
    checkboxInputElement.setAttribute('type', 'checkbox');
    checkboxInputElement.setAttribute('id', `administration-${post.boardId}${post.postId}`);
    ipAnchorElement.after(checkboxInputElement);

    let labelElement = document.createElement('label');
    labelElement.setAttribute('for', `administration-${post.boardId}${post.postId}`);
    labelElement.textContent = '\uE104';
    checkboxInputElement.after(labelElement);

    let administrationAsideElement = document.createElement('aside');
    administrationAsideElement.classList.add('administration');

    if (authorization.permissionBanCreate === true) {
      let boardBanCreateAnchorElement = document.createElement('a');
      boardBanCreateAnchorElement.setAttribute('href', `/board/${post.boardId}/administration/ban/create?ipVersion=${post.ipVersion}&ipNumber=${post.ipNumber}`);
      boardBanCreateAnchorElement.textContent = 'Board - Administration - Ban Create';
      administrationAsideElement.appendChild(boardBanCreateAnchorElement);
    }

    if (authorization.permissionPostDelete === true) {
      let boardPostDeleteAnchorElement = document.createElement('a');
      boardPostDeleteAnchorElement.setAttribute('href', `/board/${post.boardId}/administration/post/${post.postId}/delete`);
      boardPostDeleteAnchorElement.textContent = 'Board - Administration - Post Delete';
      administrationAsideElement.appendChild(boardPostDeleteAnchorElement);
    }

    if (post.file === true && post.fileDeleted === false && authorization.permissionPostDeleteFile === true) {
      let boardPostDeleteFileAnchorElement = document.createElement('a');
      boardPostDeleteFileAnchorElement.setAttribute('href', `/board/${post.boardId}/administration/post/${post.postId}/delete-file`);
      boardPostDeleteFileAnchorElement.textContent = 'Board - Administration - Post Delete File';
      administrationAsideElement.appendChild(boardPostDeleteFileAnchorElement);
    }

    if (authorization.permissionPostEdit === true) {
      let boardPostUpdateAnchorElement = document.createElement('a');
      boardPostUpdateAnchorElement.setAttribute('href', `/board/${post.boardId}/administration/post/${post.postId}/update`);
      boardPostUpdateAnchorElement.textContent = 'Board - Administration - Post Update';
      administrationAsideElement.appendChild(boardPostUpdateAnchorElement);
    }

    if (post.threadId == null && authorization.permissionThreadBumpLock === true) {
      let boardThreadBumpLockAnchorElement = document.createElement('a');
      boardThreadBumpLockAnchorElement.setAttribute('href', `/board/${post.boardId}/administration/thread/${post.postId}/bump-lock`);
      boardThreadBumpLockAnchorElement.textContent = 'Board - Administration - Thread Bump Lock';
      administrationAsideElement.appendChild(boardThreadBumpLockAnchorElement);
    }

    if (post.threadId == null && authorization.permissionThreadReplyLock === true) {
      let boardThreadReplyLockAnchorElement = document.createElement('a');
      boardThreadReplyLockAnchorElement.setAttribute('href', `/board/${post.boardId}/administration/thread/${post.postId}/reply-lock`);
      boardThreadReplyLockAnchorElement.textContent = 'Board - Administration - Thread Reply Lock';
      administrationAsideElement.appendChild(boardThreadReplyLockAnchorElement);
    }

    if (post.threadId == null && authorization.permissionThreadPin === true) {
      let boardThreadPinAnchorElement = document.createElement('a');
      boardThreadPinAnchorElement.setAttribute('href', `/board/${post.boardId}/administration/thread/${post.postId}/pin`);
      boardThreadPinAnchorElement.textContent = 'Board - Administration - Thread Pin';
      administrationAsideElement.appendChild(boardThreadPinAnchorElement);
    }

    if (post.threadId == null && authorization.permissionThreadExcessive === true) {
      let boardThreadExcessiveAnchorElement = document.createElement('a');
      boardThreadExcessiveAnchorElement.setAttribute('href', `/board/${post.boardId}/administration/thread/${post.postId}/excessive`);
      boardThreadExcessiveAnchorElement.textContent = 'Board - Administration - Thread Excessive';
      administrationAsideElement.appendChild(boardThreadExcessiveAnchorElement);
    }

    if (post.threadId == null && authorization.permissionThreadCopy === true) {
      let boardThreadCopyAnchorElement = document.createElement('a');
      boardThreadCopyAnchorElement.setAttribute('href', `/board/${post.boardId}/administration/thread/${post.postId}/copy`);
      boardThreadCopyAnchorElement.textContent = 'Board - Administration - Thread Copy';
      administrationAsideElement.appendChild(boardThreadCopyAnchorElement);
    }

    if (authorization.permissionIpDeletePosts === true) {
      let boardIpDeletePostsAnchorElement = document.createElement('a');
      boardIpDeletePostsAnchorElement.setAttribute('href', `/board/${post.boardId}/administration/ip/${post.ipVersion}/${post.ipNumber}/delete-posts`);
      boardIpDeletePostsAnchorElement.textContent = 'Board - Administration - IP Delete Posts';
      administrationAsideElement.appendChild(boardIpDeletePostsAnchorElement);
    }

    if (account.type === accountType.administrator) {
      let banCreateAnchorElement = document.createElement('a');
      banCreateAnchorElement.setAttribute('href', `/system/administration/ban/create?ipVersion=${post.ipVersion}&ipNumber=${post.ipNumber}`);
      banCreateAnchorElement.textContent = 'System - Administration - Ban Create';
      administrationAsideElement.appendChild(banCreateAnchorElement);

      let ipDeletePostsAnchorElement = document.createElement('a');
      ipDeletePostsAnchorElement.setAttribute('href', `/system/administration/ip/${post.ipVersion}/${post.ipNumber}/delete-posts`);
      ipDeletePostsAnchorElement.textContent = 'System - Administration - IP Delete Posts';
      administrationAsideElement.appendChild(ipDeletePostsAnchorElement);
    }

    labelElement.after(administrationAsideElement);
  }, false);
});

function ipVersion4NumberToIpVersion4AddressString(ipNumber) {
  return `${parseInt((ipNumber / 16777216n) % 256n)}.${parseInt((ipNumber / 65536n) % 256n)}.${parseInt((ipNumber / 256n) % 256n)}.${parseInt(ipNumber % 256n)}`;
}

function ipVersion6NumberToIpVersion6AddressString(ipNumber) {
  return `${parseInt(ipNumber / (65536n ** 7n) % 65536n).toString(16)}:${parseInt(ipNumber / (65536n ** 6n) % 65536n).toString(16)}:${parseInt(ipNumber / (65536n ** 5n) % 65536n).toString(16)}:${parseInt(ipNumber / (65536n ** 4n) % 65536n).toString(16)}:${parseInt(ipNumber / (65536n ** 3n) % 65536n).toString(16)}:${parseInt(ipNumber / (65536n ** 2n) % 65536n).toString(16)}:${parseInt(ipNumber / 65536n % 65536n).toString(16)}:${parseInt(ipNumber % 65536n).toString(16)}`;
}

function ipNumberToIpAddressString(postIpVersion, ipNumber) {
  switch (postIpVersion) {
    case ipVersion.ipVersion4:
      return ipVersion4NumberToIpVersion4AddressString(ipNumber);
    case ipVersion.ipVersion6:
      return ipVersion6NumberToIpVersion6AddressString(ipNumber);
    default:
      return '-';
  }
}
