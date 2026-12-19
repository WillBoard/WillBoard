const AccountType = {
    User: 0,
    Administrator: 1
};

const IpVersion = {
    None: 0,
    IpVersion4: 1,
    IpVersion6: 2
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

document.addEventListener("DOMContentLoaded", function (event) {
    window.addEventListener("after-create-post-section-element-event", function (event) {
        let post = event.detail.post;
        let postSectionElement = event.detail.element;
        let infoDivElement = postSectionElement.querySelector("div.info");
        let optionsAsideElement = infoDivElement.querySelector("aside.options");
        let messageDivElement = postSectionElement.querySelector("div.message");

        let ipHyperlinkElement = document.createElement("a");
        ipHyperlinkElement.classList.add("ip");
        ipHyperlinkElement.setAttribute("title", post.userAgent);
        ipHyperlinkElement.setAttribute("href", `/board/${post.boardId}/administration/ip/${post.ipVersion}/${post.ipNumber}`);
        ipHyperlinkElement.textContent = `${ipNumberToIpAddressString(post.ipVersion, post.ipNumber)}`;
        optionsAsideElement.after(ipHyperlinkElement);

        let checkboxInputElement = document.createElement("input");
        checkboxInputElement.setAttribute("type", "checkbox");
        checkboxInputElement.setAttribute("id", `administration-${post.boardId}${post.postId}`);
        ipHyperlinkElement.after(checkboxInputElement);

        let labelElement = document.createElement("label");
        labelElement.setAttribute("for", `administration-${post.boardId}${post.postId}`);
        labelElement.textContent = "\uE104";
        checkboxInputElement.after(labelElement);

        let administrationAsideElement = document.createElement("aside");
        administrationAsideElement.classList.add("administration");

        if (authorization.permissionBanCreate === true) {
            let boardBanCreateHyperlinkElement = document.createElement("a");
            boardBanCreateHyperlinkElement.setAttribute("href", `/board/${post.boardId}/administration/ban/create?ipVersion=${post.ipVersion}&ipNumber=${post.ipNumber}`);
            boardBanCreateHyperlinkElement.textContent = "Board - Administration - Ban Create";
            administrationAsideElement.appendChild(boardBanCreateHyperlinkElement);
        }

        if (authorization.permissionPostDelete === true) {
            let boardPostDeleteHyperlinkElement = document.createElement("a");
            boardPostDeleteHyperlinkElement.setAttribute("href", `/board/${post.boardId}/administration/post/${post.postId}/delete`);
            boardPostDeleteHyperlinkElement.textContent = "Board - Administration - Post Delete";
            administrationAsideElement.appendChild(boardPostDeleteHyperlinkElement);
        }

        if (post.file === true && post.fileDeleted === false && authorization.permissionPostDeleteFile === true) {
            let boardPostDeleteFileHyperlinkElement = document.createElement("a");
            boardPostDeleteFileHyperlinkElement.setAttribute("href", `/board/${post.boardId}/administration/post/${post.postId}/delete-file`);
            boardPostDeleteFileHyperlinkElement.textContent = "Board - Administration - Post Delete File";
            administrationAsideElement.appendChild(boardPostDeleteFileHyperlinkElement);
        }

        if (authorization.permissionPostEdit === true) {
            let boardPostUpdateHyperlinkElement = document.createElement("a");
            boardPostUpdateHyperlinkElement.setAttribute("href", `/board/${post.boardId}/administration/post/${post.postId}/update`);
            boardPostUpdateHyperlinkElement.textContent = "Board - Administration - Post Update";
            administrationAsideElement.appendChild(boardPostUpdateHyperlinkElement);
        }

        if (post.threadId == null && authorization.permissionThreadBumpLock === true) {
            let boardThreadBumpLockHyperlinkElement = document.createElement("a");
            boardThreadBumpLockHyperlinkElement.setAttribute("href", `/board/${post.boardId}/administration/thread/${post.postId}/bump-lock`);
            boardThreadBumpLockHyperlinkElement.textContent = "Board - Administration - Thread Bump Lock";
            administrationAsideElement.appendChild(boardThreadBumpLockHyperlinkElement);
        }

        if (post.threadId == null && authorization.permissionThreadReplyLock === true) {
            let boardThreadReplyLockHyperlinkElement = document.createElement("a");
            boardThreadReplyLockHyperlinkElement.setAttribute("href", `/board/${post.boardId}/administration/thread/${post.postId}/reply-lock`);
            boardThreadReplyLockHyperlinkElement.textContent = "Board - Administration - Thread Reply Lock";
            administrationAsideElement.appendChild(boardThreadReplyLockHyperlinkElement);
        }

        if (post.threadId == null && authorization.permissionThreadPin === true) {
            let boardThreadPinHyperlinkElement = document.createElement("a");
            boardThreadPinHyperlinkElement.setAttribute("href", `/board/${post.boardId}/administration/thread/${post.postId}/pin`);
            boardThreadPinHyperlinkElement.textContent = "Board - Administration - Thread Pin";
            administrationAsideElement.appendChild(boardThreadPinHyperlinkElement);
        }

        if (post.threadId == null && authorization.permissionThreadExcessive === true) {
            let boardThreadExcessiveHyperlinkElement = document.createElement("a");
            boardThreadExcessiveHyperlinkElement.setAttribute("href", `/board/${post.boardId}/administration/thread/${post.postId}/excessive`);
            boardThreadExcessiveHyperlinkElement.textContent = "Board - Administration - Thread Excessive";
            administrationAsideElement.appendChild(boardThreadExcessiveHyperlinkElement);
        }

        if (post.threadId == null && authorization.permissionThreadCopy === true) {
            let boardThreadCopyHyperlinkElement = document.createElement("a");
            boardThreadCopyHyperlinkElement.setAttribute("href", `/board/${post.boardId}/administration/thread/${post.postId}/copy`);
            boardThreadCopyHyperlinkElement.textContent = "Board - Administration - Thread Copy";
            administrationAsideElement.appendChild(boardThreadCopyHyperlinkElement);
        }

        if (authorization.permissionIpDeletePosts === true) {
            let boardIpDeletePostsHyperlinkElement = document.createElement("a");
            boardIpDeletePostsHyperlinkElement.setAttribute("href", `/board/${post.boardId}/administration/ip/${post.ipVersion}/${post.ipNumber}/delete-posts`);
            boardIpDeletePostsHyperlinkElement.textContent = "Board - Administration - IP Delete Posts";
            administrationAsideElement.appendChild(boardIpDeletePostsHyperlinkElement);
        }

        if (account.type === AccountType.Administrator) {
            let banCreateHyperlinkElement = document.createElement("a");
            banCreateHyperlinkElement.setAttribute("href", `/system/administration/ban/create?ipVersion=${post.ipVersion}&ipNumber=${post.ipNumber}`);
            banCreateHyperlinkElement.textContent = "System - Administration - Ban Create";
            administrationAsideElement.appendChild(banCreateHyperlinkElement);

            let ipDeletePostsHyperlinkElement = document.createElement("a");
            ipDeletePostsHyperlinkElement.setAttribute("href", `/system/administration/ip/${post.ipVersion}/${post.ipNumber}/delete-posts`);
            ipDeletePostsHyperlinkElement.textContent = "System - Administration - IP Delete Posts";
            administrationAsideElement.appendChild(ipDeletePostsHyperlinkElement);
        }

        labelElement.after(administrationAsideElement);
    }, false);
});

function ipVersion4NumberToIpVersion4AddressString(ipNumber) {
    return parseInt((ipNumber / 16777216n) % 256n) + "." + parseInt((ipNumber / 65536n) % 256n) + "." + parseInt((ipNumber / 256n) % 256n) + "." + parseInt(ipNumber % 256n);
}

function ipVersion6NumberToIpVersion6AddressString(ipNumber) {
    return (parseInt(ipNumber / (65536n ** 7n) % 65536n)).toString(16) + ":" + (parseInt(ipNumber / (65536n ** 6n) % 65536n)).toString(16) + ":" + (parseInt(ipNumber / (65536n ** 5n) % 65536n)).toString(16) + ":" + (parseInt(ipNumber / (65536n ** 4n) % 65536n)).toString(16) + ":" + (parseInt(ipNumber / (65536n ** 3n) % 65536n)).toString(16) + ":" + (parseInt(ipNumber / (65536n ** 2n) % 65536n)).toString(16) + ":" + (parseInt(ipNumber / 65536n % 65536n)).toString(16) + ":" + (parseInt(ipNumber % 65536n)).toString(16);
}

function ipNumberToIpAddressString(ipVersion, ipNumber) {
    switch (ipVersion) {
        case IpVersion.IpVersion4:
            return ipVersion4NumberToIpVersion4AddressString(ipNumber);
        case IpVersion.IpVersion6:
            return ipVersion6NumberToIpVersion6AddressString(ipNumber);
        default:
            return "-";
    }
}