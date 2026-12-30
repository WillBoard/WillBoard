const fileExpandConfigurationKey = 'file-expand';

let fileExpandConfiguration = {
  volume: 1,
  loop: false
};

if (localStorage.getItem(fileExpandConfigurationKey) == null) {
  localStorage.setItem(fileExpandConfigurationKey, JSON.stringify(fileExpandConfiguration));
}
else {
  fileExpandConfiguration = JSON.parse(localStorage.getItem(fileExpandConfigurationKey));
}

function updatePlayerVolumeConfiguration(event) {
  fileExpandConfiguration.volume = event.currentTarget.value;
  localStorage.setItem(fileExpandConfigurationKey, JSON.stringify(fileExpandConfiguration));
}

function updatePlayerLoopConfiguration(event) {
  fileExpandConfiguration.loop = event.target.checked;
  localStorage.setItem(fileExpandConfigurationKey, JSON.stringify(fileExpandConfiguration));
}

document.addEventListener('DOMContentLoaded', function (event) {
  document.querySelector('aside .settings').appendChild(createInputRangeSettingElement('Player volume', fileExpandConfiguration.volume, 0, 1, 0.01, 'change', updatePlayerVolumeConfiguration));
  document.querySelector('aside .settings').appendChild(createCheckboxSettingElement('Player loop', fileExpandConfiguration.loop, 'change', updatePlayerLoopConfiguration));

  let fileDivElementCollection = document.querySelectorAll('.file[data-mime]');
  for (let fileDivElement of fileDivElementCollection) {
    fileDivElement.addEventListener('click', fileExpand);
  }

  window.addEventListener('after-create-post-section-element-event', function (event) {
    let postSectionElement = event.detail.element;
    let fileDivElement = postSectionElement.querySelector('.file[data-mime]');

    if (fileDivElement == null) {
      return;
    }

    fileDivElement.addEventListener('click', fileExpand);
  }, false);
});

function fileExpand(event) {
  event.preventDefault();
  let source = event.currentTarget.querySelector('a').getAttribute('href');
  let mime = event.currentTarget.getAttribute('data-mime');

  let imagePreviewMimeTypeArray = ['image/jpeg', 'image/png', 'image/gif', 'image/bmp', 'image/webp'];
  let audioPreviewMimeTypeArray = ['audio/webm', 'audio/mpeg', 'audio/flac'];
  let videoPreviewMimeTypeArray = ['video/webm', 'video/mp4'];

  let fileExpandDivElement = document.createElement('div');
  fileExpandDivElement.classList.add('file-expand');
  fileExpandDivElement.addEventListener('click', closeFileExpand);

  let figureElement = document.createElement('figure');

  let informationDivElement = document.createElement('div');
  informationDivElement.classList.add('header');

  let nameAnchorElement = document.createElement('a');
  nameAnchorElement.textContent = mime;
  informationDivElement.appendChild(nameAnchorElement);

  let closeButtonElement = document.createElement('button');
  closeButtonElement.textContent = '\uE711';
  closeButtonElement.classList.add('icon');
  closeButtonElement.classList.add('close');
  closeButtonElement.addEventListener('click', closeFileExpand);
  informationDivElement.appendChild(closeButtonElement);

  figureElement.appendChild(informationDivElement);

  if (imagePreviewMimeTypeArray.includes(mime) === true) {
    let imgElement = document.createElement('img');
    imgElement.setAttribute('src', source);
    figureElement.appendChild(imgElement);
  }
  else if (audioPreviewMimeTypeArray.includes(mime) === true) {
    let mediaElement = document.createElement('audio');
    mediaElement.volume = fileExpandConfiguration.volume;
    mediaElement.loop = fileExpandConfiguration.loop;
    mediaElement.setAttribute('src', source);
    mediaElement.setAttribute('preload', 'metadata');
    mediaElement.addEventListener('loadedmetadata', handlePlayerLoadedMetadata);
    mediaElement.addEventListener('timeupdate', handlePlayerTimeUpdate);
    mediaElement.addEventListener('ended', handleEndedPlayer);
    figureElement.appendChild(mediaElement);
  }
  else if (videoPreviewMimeTypeArray.includes(mime) === true) {
    let mediaElement = document.createElement('video');
    mediaElement.volume = fileExpandConfiguration.volume;
    mediaElement.loop = fileExpandConfiguration.loop;
    mediaElement.setAttribute('src', source);
    mediaElement.setAttribute('preload', 'metadata');
    mediaElement.addEventListener('loadedmetadata', handlePlayerLoadedMetadata);
    mediaElement.addEventListener('timeupdate', handlePlayerTimeUpdate);
    mediaElement.addEventListener('ended', handleEndedPlayer);
    figureElement.appendChild(mediaElement);
  }

  let controlDivElement = document.createElement('div');
  controlDivElement.classList.add('controls');

  if (imagePreviewMimeTypeArray.includes(mime) === true) {
    let unscaleButtonElement = document.createElement('button');
    unscaleButtonElement.textContent = '\uE799';
    unscaleButtonElement.classList.add('icon');
    unscaleButtonElement.classList.add('unscale');
    unscaleButtonElement.addEventListener('click', toggleUnscaleImage);
    controlDivElement.appendChild(unscaleButtonElement);
  }

  if (audioPreviewMimeTypeArray.includes(mime) === true || videoPreviewMimeTypeArray.includes(mime) === true) {
    let progressElement = document.createElement('progress');
    progressElement.setAttribute('value', '0');
    progressElement.setAttribute('min', '0');
    progressElement.classList.add('progress');
    progressElement.addEventListener('click', updatePlayerProgress);
    controlDivElement.appendChild(progressElement);

    let playButtonElement = document.createElement('button');
    playButtonElement.textContent = '\uE102';
    playButtonElement.classList.add('icon');
    playButtonElement.classList.add('play');
    playButtonElement.addEventListener('click', playPlayer);
    controlDivElement.appendChild(playButtonElement);

    let currentTimeElement = document.createElement('time');
    currentTimeElement.textContent = '00:00';
    currentTimeElement.classList.add('current-time');
    controlDivElement.appendChild(currentTimeElement);

    let durationTimeElement = document.createElement('time');
    durationTimeElement.textContent = '00:00';
    durationTimeElement.classList.add('duration-time');
    controlDivElement.appendChild(durationTimeElement);

    let stopButtonElement = document.createElement('button');
    stopButtonElement.textContent = '\uE73B';
    stopButtonElement.classList.add('icon');
    stopButtonElement.classList.add('stop');
    stopButtonElement.addEventListener('click', stopPlayer);
    controlDivElement.appendChild(stopButtonElement);

    let loopButtonElement = document.createElement('button');
    loopButtonElement.checked = fileExpandConfiguration.loop;
    loopButtonElement.textContent = '\uE149';
    loopButtonElement.classList.add('icon');
    loopButtonElement.classList.add('loop');
    loopButtonElement.addEventListener('click', toggleLoopPlayer);
    controlDivElement.appendChild(loopButtonElement);

    let muteButtonElement = document.createElement('button');
    muteButtonElement.textContent = '\uE995';
    muteButtonElement.classList.add('icon');
    muteButtonElement.classList.add('mute');
    muteButtonElement.addEventListener('click', toggleMutePlayer);
    controlDivElement.appendChild(muteButtonElement);

    let volumeProgressElement = document.createElement('progress');
    volumeProgressElement.setAttribute('value', fileExpandConfiguration.volume);
    volumeProgressElement.setAttribute('min', '0');
    volumeProgressElement.setAttribute('max', '1');
    volumeProgressElement.classList.add('volume');
    volumeProgressElement.addEventListener('click', updatePlayerVolume);
    controlDivElement.appendChild(volumeProgressElement);
  }

  figureElement.appendChild(controlDivElement);
  fileExpandDivElement.appendChild(figureElement);
  document.querySelector('body').appendChild(fileExpandDivElement);
}

function updatePlayerProgress(event) {
  let figureElement = document.querySelector('div.file-expand > figure');
  let mediaElement = figureElement.querySelector('video, audio');
  let progressElement = figureElement.querySelector('progress.progress');

  let position = (event.pageX - progressElement.offsetLeft) / progressElement.offsetWidth;
  mediaElement.currentTime = position * mediaElement.duration;
}

function updatePlayerVolume(event) {
  let figureElement = document.querySelector('div.file-expand > figure');
  let mediaElement = figureElement.querySelector('video, audio');
  let volumeProgressElement = figureElement.querySelector('progress.volume');

  let position = (event.pageX - volumeProgressElement.offsetLeft) / volumeProgressElement.offsetWidth;
  volumeProgressElement.setAttribute('value', position);
  mediaElement.volume = position;
}

function playPlayer(event) {
  let figureElement = document.querySelector('div.file-expand > figure');
  let mediaElement = figureElement.querySelector('video, audio');
  let playButtonElement = figureElement.querySelector('button.play');

  if (mediaElement.paused === true || mediaElement.ended === true) {
    mediaElement.play();
    playButtonElement.textContent = '\uE103';
  }
  else {
    mediaElement.pause();
    playButtonElement.textContent = '\uE102';
  }
}

function stopPlayer(event) {
  let figureElement = document.querySelector('div.file-expand > figure');
  let mediaElement = figureElement.querySelector('video, audio');
  let playButtonElement = figureElement.querySelector('button.play');
  let progressElement = figureElement.querySelector('progress.progress');

  mediaElement.pause();
  mediaElement.currentTime = 0;
  progressElement.value = 0;
  playButtonElement.textContent = '\uE102';
}

function toggleLoopPlayer(event) {
  let figureElement = document.querySelector('div.file-expand > figure');
  let mediaElement = figureElement.querySelector('video, audio');

  if (mediaElement.loop === true) {
    mediaElement.loop = false;
  }
  else {
    mediaElement.loop = true;
  }
}

function toggleMutePlayer(event) {
  let figureElement = document.querySelector('div.file-expand > figure');
  let mediaElement = figureElement.querySelector('video, audio');
  let muteButtonElement = figureElement.querySelector('button.mute');

  if (mediaElement.muted === true) {
    mediaElement.muted = false;
    muteButtonElement.textContent = '\uE995';
  }
  else {
    mediaElement.muted = true;
    muteButtonElement.textContent = '\uE198';
  }
}

function handlePlayerLoadedMetadata(event) {
  let figureElement = document.querySelector('div.file-expand > figure');

  if (figureElement == null) {
    return;
  }

  let mediaElement = figureElement.querySelector('video, audio');

  if (mediaElement == null) {
    return;
  }

  let playButtonElement = figureElement.querySelector('button.play');
  let progressElement = figureElement.querySelector('progress.progress');
  let durationTimeElement = figureElement.querySelector('time.duration-time');

  progressElement.setAttribute('max', mediaElement.duration);
  durationTimeElement.textContent = generatePlayerTimeDuration(mediaElement.duration);
  mediaElement.play();
  playButtonElement.textContent = '\uE103';
}

function handlePlayerTimeUpdate(event) {
  let figureElement = document.querySelector('div.file-expand > figure');

  if (figureElement == null) {
    return;
  }

  let mediaElement = figureElement.querySelector('video, audio');

  if (mediaElement == null) {
    return;
  }

  let progressElement = figureElement.querySelector('progress.progress');
  let currentTimeElement = figureElement.querySelector('time.current-time');

  progressElement.value = mediaElement.currentTime;
  currentTimeElement.textContent = generatePlayerTimeDuration(mediaElement.currentTime);
}

function handleEndedPlayer(event) {
  let figureElement = document.querySelector('div.file-expand > figure');
  let playButtonElement = figureElement.querySelector('button.play');

  playButtonElement.textContent = '\uE102';
}

function closeFileExpand(event) {
  if (event.target === document.querySelector('div.file-expand') || event.target === document.querySelector('div.file-expand button.close')) {
    if (document.querySelector('div.file-expand > figure > video, div.file-expand > figure > audio') != null) {
      stopPlayer(event);
    }
    document.querySelector('div.file-expand').remove();
  }
}

function generatePlayerTimeDuration(time) {
  let secondsNumber = parseInt(time, 10);
  let minutes = Math.floor(secondsNumber / 60);
  let seconds = secondsNumber - (minutes * 60);

  if (minutes < 10) {
    minutes = `0${minutes}`;
  }
  if (seconds < 10) {
    seconds = `0${seconds}`;
  }
  return `${minutes}:${seconds}`;
}

function toggleUnscaleImage(event) {
  let buttonElement = event.target;
  let figureElement = buttonElement.closest('figure');
  let imgElement = figureElement.querySelector('img');
  if (imgElement.hasAttribute('data-unscale') === true) {
    imgElement.removeAttribute('data-unscale');
    imgElement.removeEventListener('mousemove', moveUnscaleImage);
    imgElement.style.objectPosition = null;
    imgElement.style.width = null;
    imgElement.style.height = null;
  }
  else {
    imgElement.setAttribute('data-unscale', 'true');
    imgElement.addEventListener('mousemove', moveUnscaleImage);
    imgElement.style.width = `${imgElement.naturalWidth}px`;
    imgElement.style.height = `${imgElement.naturalHeight}px`;
  }
}

function moveUnscaleImage(event) {
  let imgElement = event.target;
  let width = (event.clientX - imgElement.offsetLeft) / imgElement.offsetWidth * 100;
  let height = (event.clientY - imgElement.offsetTop) / imgElement.offsetHeight * 100;
  imgElement.style.objectPosition = `${width}% ${height}%`;
}
