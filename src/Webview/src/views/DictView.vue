<template>
    <div id="root">
        <div id="main">
            <div style="display: flex; ">
                <input id="searchbox" v-model="searchText" type="text" @keydown.enter="search(searchText)"
                    @dblclick="searchText = ''">
            </div>

            <div style="margin-top: 10px;">
                <a :href="'https://www.mojidict.com/searchText/' + searchText" target="_blank">MOJi</a>
                <!-- <span> / </span>
                <a :href="'https://www.weblio.jp/content/' + searchText" target="_blank">Weblio</a>
                <span> / </span>
                <a :href="'https://dic.nicovideo.jp/a/' + searchText" target="_blank">ニコニコ</a> -->

                <span v-for="ext in extensions">
                    <span> / </span>
                    <a href=""
                        @click.prevent="runExtension(ext, searchText, '', currentText)">
                        {{ ext }}
                    </a>
                </span>
            </div>

            <div v-for="item in searchResult">
                <hr>
                <h2 style="font-size: 1.7em; margin-bottom: 10px; margin-top: 2px;">{{ item.title }}</h2>
                <span class="explain">
                    <h3 v-if="!item.detail">{{ item.excerpt }}</h3>
                    <ol v-else>
                        <template v-for="i in item.detail" :key="item.relaId">
                            <li style="font-size: 1.2em; margin: 4px 0px; font-weight: 800;">{{ i.main }}<span
                                    v-if="i.sub != ''" style="font-weight: 500;">（{{ i.sub }}）</span></li>
                        </template>
                    </ol>
                </span>
                <div style="margin-top: 8px;">
                    <!-- <a @click="fetchMojiDetail(item.targetId)" href="#" style="color:orangered">debug</a>
                    <br> -->
                    <a :href="'https://www.mojidict.com/details/' + item.targetId" target="_blank">[MOJi]</a>
                    <!-- <span> / </span> -->
                    <!-- 
                    item.title 格式长这样：
                    寿司 | すし ②①
                    split 之后：
                    寿司
                -->
                    <!-- <a :href="'https://www.weblio.jp/content/' + item.title.split(' |')[0]" target="_blank">Weblio</a>

                    <span> / </span>
                    <a :href="'https://dic.nicovideo.jp/a/' + item.title.split(' |')[0]" target="_blank">ニコニコ</a> -->
                    <span v-for="ext in extensions">
                        <span> / </span>
                        <a href=""
                            @click.prevent="runExtension(ext, item.title.split(' |')[0], itemExplain(item), currentText)">
                            {{ ext }}
                        </a>
                    </span>
                </div>
            </div>
        </div>

    </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted, watch } from 'vue';

import axios from 'axios';

const app_id = 'E62VyFVLMiW7kvbtVq3p';

const searchResult = ref([])
const searchText = ref('')
const currentText = ref('')
const extensions = ref([])

onMounted(() => {
    window.chrome.webview.addEventListener('message', handleMessage)
    window.chrome.webview.postMessage("INIT")
})

onUnmounted(() => {
    // 避免热重载后重复注册事件
    window.chrome.webview.removeEventListener('message', handleMessage)
})

function handleMessage(event) {
    const { type, payload } = event.data

    console.log(type, payload)
    switch (type) {
        case 'init.extensions':
            extensions.value = payload
            break
        case 'searchText':
            search(payload)
            break
        case 'setCurrentText':
            setCurrentText(payload)
            break
    }
}

const cahce_search = {}

let appendMode = false

async function search(text) {
    if (text.trim() == "") {
        searchResult.value.splice(0, searchResult.value.length)
        return
    }
    if (text.startsWith("APPEND")) {
        if (appendMode) {
            searchText.value += text.slice(6)
        } else {
            searchText.value = text.slice(6)
        }
        appendMode = true
    } else {
        appendMode = false
        searchText.value = text
    }
    let response = null
    if (cahce_search[searchText.value]) {
        console.log("cache search hit")
        response = cahce_search[searchText.value]
    } else {
        const url = 'mojiapi/parse/functions/union-api';
        const payload = {
            functions: [
                {
                    name: 'search-all',
                    params: {
                        text: searchText.value,
                        types: [102, 106, 103]
                    }
                }
            ],
            g_ver: "v4.10.0.20250514",
            _ApplicationId: app_id
        };
        response = await axios.post(url, payload)
    }
    if (response.status === 200) {
        cahce_search[searchText.value] = response
        let result = response.data.result.results['search-all'].result.word.searchResult
        searchResult.value = result
        searchResult.value.forEach(async (x) => {
            x.detail = await fetchMojiDetail(x.targetId)
        })
        // console.log(searchResult.value)
    } else {
        console.error('请求失败:', response.data.error);
    }
}
function setCurrentText(text) {
    currentText.value = text
}

window.searchText = search
window.setCurrentText = setCurrentText

function runExtension(extName, word, explain, sentence) {
    window.chrome.webview.postMessage("EXT" + JSON.stringify({ extName: extName, word: word, explain: explain, sentence: sentence }))
}

function itemExplain(item) {
    if (item.detail) {
        let explain = ""
        const keys = Object.keys(item.detail)
        if (keys.length == 1) {
            if (item.detail[keys[0]].sub != "") {
                return `<li><b>${item.detail[keys[0]].main}</b>（${item.detail[keys[0]].sub}）</li>`
            } else {
                return `<li><b>${item.detail[keys[0]].main}</b></li>`
            }
        }
        explain = "<ol>"
        keys.forEach((key) => {
            explain += `<li><b>${item.detail[key].main}</b>`
            if (item.detail[key].sub != '') {
                explain += `（${item.detail[key].sub}）`
            }
            explain += '</li>'
        })
        explain += "</ol>"
        return explain
    } else {
        return item.excerpt
    }
}

const cache_detail = {}

async function fetchMojiDetail(obj_id) {
    let response = {}
    if (cache_detail[obj_id]) {
        console.log("cache detail hit")
        response = cache_detail[obj_id]
    }
    else {
        const url = 'mojiapi/parse/functions/web-word-fetchLatest';
        const payload = {
            itemsJson: [
                {
                    objectId: obj_id
                }
            ],
            skipAccessories: false,
            _ApplicationId: app_id
        };

        response = await axios.post(url, payload)
    }
    // console.log(response.data)
    let result = {};
    try {
        // console.log(response.data.result["104"])
        response.data.result["104"].filter((x) => x.lang == "zh-CN").forEach((x) => {
            result[x.relaId] = { main: x.title, sub: "" }
        })
        response.data.result["104"].filter((x) => x.lang != "zh-CN").forEach((x) => {
            if (result[x.relaId]) {
                result[x.relaId].sub = x.title
            } else {
                result[x.relaId] = { main: x.title, sub: "" }
            }
        })
        cache_detail[obj_id] = response
    } catch (error) {
        console.log(error)
        result = null
    }
    // console.log(result)
    return result
}
</script>

<style scoped>
#root {
    flex: 1;
    padding: 8px;
    text-align: left;
    display: flex;
    flex-direction: column;
    overflow: hidden;
    scrollbar-width: none;

}

#main {
    flex: 5;
    overflow: auto;
    scrollbar-width: thin;
}

#bottom {
    flex: 1;
    display: flex;
    flex-direction: column;
}

#searchbox {
    text-align: center;
    font-size: 2em;
    border-radius: 20px;
    padding: 8px;
    width: 100%;
}

#current-text {
    flex: 1;
    font-size: 1.2em;
    resize: none;
    /* border: none; */
    outline: none;
    overflow: auto;
}
</style>