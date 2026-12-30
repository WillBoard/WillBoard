const fastReplyConfigurationKey = 'fast-reply';

let fastReplyConfiguration = {
  availability: true
};

let fastReplyState = false;

let formPositionX = 0;
let formPositionY = 0;

if (localStorage.getItem(fastReplyConfigurationKey) == null) {
  localStorage.setItem(fastReplyConfigurationKey, JSON.stringify(fastReplyConfiguration));
}
else {
  fastReplyConfiguration = JSON.parse(localStorage.getItem(fastReplyConfigurationKey));
}

function updateAvailabilityFastReplyConfiguration(event) {
  fastReplyConfiguration.availability = event.target.checked;
  localStorage.setItem(fastReplyConfigurationKey, JSON.stringify(fastReplyConfiguration));
}

document.addEventListener('DOMContentLoaded', function (event) {
  document.querySelector('aside .settings').appendChild(createCheckboxSettingElement('Fast reply', fastReplyConfiguration.availability, 'change', updateAvailabilityFastReplyConfiguration));

  if (fastReplyConfiguration.availability == null || fastReplyConfiguration.availability === false) {
    return;
  }

  if (viewConfiguration.boardViewType !== boardViewType.classicBoard && viewConfiguration.boardViewType !== boardViewType.classicThread) {
    return;
  }

  let replyAnchorElementCollection = document.querySelectorAll('section > .info > a.reply');
  for (let replyAnchorElement of replyAnchorElementCollection) {
    replyAnchorElement.addEventListener('click', activateFastReply);
  }

  window.addEventListener('after-create-post-section-element-event', function (event) {
    let postSectionElement = event.detail.element;
    let replyAnchorElement = postSectionElement.querySelector('section > .info > a.reply');
    replyAnchorElement.addEventListener('click', activateFastReply);
  }, false);
});

function activateFastReply(event) {
  if (fastReplyState === false && window.scrollY > document.querySelector('header').offsetHeight) {
    fastReplyState = true;
    document.querySelector('body > header').setAttribute('style', `padding-top:${document.querySelector('section.post').offsetHeight + parseInt(getComputedStyle(document.querySelector('section.post')).marginTop) + parseInt(getComputedStyle(document.querySelector('section.post')).marginBottom)}px`);
    document.querySelector('section.post').classList.add('fixed');

    let postFormElement = document.querySelector('section.post form');
    let closeFastReplyAsideElement = document.createElement('aside');
    closeFastReplyAsideElement.classList.add('close-fast');
    closeFastReplyAsideElement.innerText = '\uE711';
    closeFastReplyAsideElement.addEventListener('click', removeFastReply);
    postFormElement.appendChild(closeFastReplyAsideElement);

    let moveFastReplyAsideElement = document.createElement('aside');
    moveFastReplyAsideElement.classList.add('move-fast');
    moveFastReplyAsideElement.innerText = '\uE759';
    moveFastReplyAsideElement.addEventListener('mousedown', formDragStart);
    moveFastReplyAsideElement.addEventListener('touchstart', formDragStart);
    postFormElement.appendChild(moveFastReplyAsideElement);

    document.addEventListener('scroll', checkRemoveFastReply);
  }

  event.preventDefault();
}

function removeFastReply() {
  fastReplyState = false;
  document.querySelector('body > header').removeAttribute('style');
  document.querySelector('section.post').classList.remove('fixed');
  document.querySelector('section.post').style.top = null;
  document.querySelector('section.post').style.left = null;
  document.querySelector('section.post form').removeChild(document.querySelector('section.post form aside.close-fast'));
  document.querySelector('section.post form').removeChild(document.querySelector('section.post form aside.move-fast'));
  document.removeEventListener('scroll', checkRemoveFastReply);
}

function checkRemoveFastReply() {
  if (fastReplyState === true && window.scrollY < document.querySelector('header').offsetHeight) {
    removeFastReply();
  }
}

function formDragStart(event) {
  event.preventDefault();

  if (event.type === 'mousedown') {
    formPositionX = event.clientX;
    formPositionY = event.clientY;
  }

  if (event.type === 'touchstart') {
    formPositionX = event.changedTouches[0].clientX;
    formPositionY = event.changedTouches[0].clientY;
  }

  document.addEventListener('mouseup', formDragEnd);
  document.addEventListener('touchend', formDragEnd);
  document.addEventListener('touchcancel', formDragEnd);
  document.addEventListener('mousemove', formDragMove);
  document.addEventListener('touchmove', formDragMove);
}

function formDragMove(event) {
  let postSectionElement = document.querySelector('body > header > section.post');

  let newFormPositionX = 0;
  let newFormPositionY = 0;

  if (event.type === 'mousemove') {
    event.preventDefault();

    newFormPositionX = formPositionX - event.clientX;
    newFormPositionY = formPositionY - event.clientY;
    formPositionX = event.clientX;
    formPositionY = event.clientY;
  }

  if (event.type === 'touchmove') {
    newFormPositionX = formPositionX - event.touches[0].clientX;
    newFormPositionY = formPositionY - event.touches[0].clientY;
    formPositionX = event.changedTouches[0].clientX;
    formPositionY = event.changedTouches[0].clientY;
  }

  postSectionElement.style.top = `${postSectionElement.offsetTop - newFormPositionY}px`;
  postSectionElement.style.left = `${postSectionElement.offsetLeft - newFormPositionX}px`;
}

function formDragEnd() {
  document.removeEventListener('mouseup', formDragEnd);
  document.removeEventListener('touchend', formDragEnd);
  document.removeEventListener('touchcancel', formDragEnd);
  document.removeEventListener('mousemove', formDragMove);
  document.removeEventListener('touchmove', formDragMove);
}
