document.addEventListener('DOMContentLoaded', function (event) {
  if (viewConfiguration.boardViewType !== boardViewType.classicBoard) {
    return;
  }

  let threadArticleElementCollection = document.querySelectorAll('article.thread');
  for (let threadArticleElement of threadArticleElementCollection) {
    addExpandReplies(threadArticleElement);
  }

  window.addEventListener('after-create-thread-article-element-event', function (event) {
    let threadArticleElement = event.detail.element;
    addExpandReplies(threadArticleElement);
  }, false);
});

function addExpandReplies(threadArticleElement) {
  let replyPreviewMaximum = threadArticleElement.getAttribute('data-pinned') === 'true' ? boardConfiguration.threadPinReplyPreviewMaximum : boardConfiguration.threadReplyPreviewMaximum;
  let replyCount = parseInt(threadArticleElement.getAttribute('data-reply-count'));
  threadArticleElement.setAttribute('data-replies-expanded', 'false');

  if (replyCount > replyPreviewMaximum) {
    let omittedRepliesDivElement = threadArticleElement.querySelector('section.thread .replies-omitted');
    let showAnchorElement = omittedRepliesDivElement.querySelector('a');
    showAnchorElement.addEventListener('click', toggleExpandRepliesAsync);
  }
}

async function toggleExpandRepliesAsync(event) {
  event.preventDefault();

  let currentTargetElement = event.currentTarget;
  let threadArticleElement = currentTargetElement.closest('article.thread');
  let boardId = threadArticleElement.getAttribute('data-boardid');
  let threadId = threadArticleElement.getAttribute('data-threadid');

  let replyPreviewMaximum = threadArticleElement.getAttribute('data-pinned') === 'true' ? boardConfiguration.threadPinReplyPreviewMaximum : boardConfiguration.threadReplyPreviewMaximum;

  if (threadArticleElement.getAttribute('data-replies-expanded') === 'false') {
    currentTargetElement.style.cursor = 'wait';

    let replyCollection = await getRepliesAsync(boardId, threadId);

    currentTargetElement.style.cursor = null;

    if (replyCollection != null) {
      let replySectionElementCollection = threadArticleElement.querySelectorAll('section.reply');
      for (let replySectionElement of replySectionElementCollection) {
        replySectionElement.remove();
      }

      for (let reply of replyCollection) {
        let replySectionElement = createPostSectionElement(reply);
        threadArticleElement.appendChild(replySectionElement);
      }

      currentTargetElement.textContent = localization.hide;
      currentTargetElement.previousElementSibling.textContent = parseInt(currentTargetElement.previousElementSibling.previousElementSibling.textContent) > 1 ? `${localization.repliesExpanded}.` : `${localization.replyExpanded}.`;
      threadArticleElement.setAttribute('data-replies-expanded', 'true');
    }
  }
  else {
    let replySectionElementCollection = threadArticleElement.querySelectorAll('section.reply');
    for (let ri = 0; ri < replySectionElementCollection.length - replyPreviewMaximum; ri++) {
      replySectionElementCollection[ri].remove();
    }
    threadArticleElement.setAttribute('data-replies-expanded', 'false');
    currentTargetElement.textContent = localization.show;
    currentTargetElement.previousElementSibling.textContent = parseInt(currentTargetElement.previousElementSibling.previousElementSibling.textContent) > 1 ? `${localization.repliesOmitted}.` : `${localization.replyOmitted}.`;
  }
}
