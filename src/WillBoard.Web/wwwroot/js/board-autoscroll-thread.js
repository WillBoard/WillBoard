const autoscrollThreadConfigurationKey = 'autoscroll-thread';

let autoscrollThreadConfiguration = {
  availability: true
};

if (localStorage.getItem(autoscrollThreadConfigurationKey) == null) {
  localStorage.setItem(autoscrollThreadConfigurationKey, JSON.stringify(autoscrollThreadConfiguration));
}
else {
  autoscrollThreadConfiguration = JSON.parse(localStorage.getItem(autoscrollThreadConfigurationKey));
}

function updateAvailabilityAutoscrollThreadConfiguration(event) {
  autoscrollThreadConfiguration.availability = event.target.checked;
  localStorage.setItem(autoscrollThreadConfigurationKey, JSON.stringify(autoscrollThreadConfiguration));
}

document.addEventListener('DOMContentLoaded', function (event) {
  document.querySelector('aside .settings').appendChild(createCheckboxSettingElement('Autoscroll thread when bottom', autoscrollThreadConfiguration.availability, 'change', updateAvailabilityAutoscrollThreadConfiguration));

  if (autoscrollThreadConfiguration.availability == null || autoscrollThreadConfiguration.availability === false) {
    return;
  }

  if (viewConfiguration.boardViewType !== boardViewType.classicThread) {
    return;
  }

  window.addEventListener('after-create-synchronization-event', function (event) {
    let post = event.detail;
    scrollThreadToBottom(post);
  }, false);
});

function scrollThreadToBottom(post) {
  let threadArticleElement = document.querySelector(`main article.thread[data-boardid='${post.boardId}'][data-threadid='${post.threadId}']`);

  if (threadArticleElement == null) {
    return;
  }

  let replySectionElement = threadArticleElement.querySelector(`section.reply[data-postid='${post.postId}']`);

  if (replySectionElement == null) {
    return;
  }

  let offsetHeight = replySectionElement.offsetHeight;
  let computedStyle = getComputedStyle(replySectionElement);
  let fullHeight = offsetHeight + parseInt(computedStyle.marginTop) + parseInt(computedStyle.marginBottom);
  if ((window.innerHeight + window.scrollY + fullHeight) >= document.body.querySelector('main').offsetHeight) {
    window.scrollTo(0, document.body.scrollHeight);
  }
}
