<template>
    <div id="root" @dblclick="postMessage('DBLCLICK')" @mousedown.ctrl="postMessage('MOUSEDOWN')" @click.right.prevent>
        <ruby v-for="item in data" @mouseenter="showTooltip(item, $event.currentTarget)" @mouseleave="hideTooltip">
            <a @mousedown.middle.prevent="postMessage('[CMD]' + lookupWord(item))"
                @click.exact.prevent="postMessage(lookupWord(item))"
                @click.shift.prevent="postMessage('APPEND' + item.surface)"
                :class="item.pos === '助詞' ? 'particle' : '' + item.pos === '名詞' ? 'noun' : ''" class="unselectable">{{
                    item.surface }}</a>
            <rt @click="setKatakanaBlacklist(item)"
                :class="{ 'in-blacklist': katakana_blacklist.has(item.surface), 'english': shouldShowEnglish(item) }"
                class="unselectable">
                {{ itemRuby(item) }}
            </rt>
        </ruby>
        <div v-if="definitions" ref="tooltip" class="tooltip" role="tooltip"
            @mouseenter="cancelHide" @mouseleave="hideTooltip">
            <div v-for="{ reading, meaning } in definitions" :key="reading">
                <span v-if="reading" class="reading">{{ reading }} · </span>{{ meaning }}
            </div>
        </div>
        <div id="div-translate">{{ translationText }}</div>
    </div>
</template>


<script setup>
import { ref, shallowRef, computed, watchPostEffect, onMounted, onUnmounted } from 'vue';
import Kuroshiro from "kuroshiro";
import { googleTranslation, googleTransTk, googleTransV2 } from "../googleTrans";
const data = ref([])
const thesaurus = shallowRef({})
const hovered = shallowRef(null)
const tooltip = ref(null)
let hideTimer

function cancelHide() {
    clearTimeout(hideTimer)
}

function showTooltip(item, el) {
    cancelHide()
    hovered.value = { item, el }
}

function hideTooltip() {
    cancelHide()
    hideTimer = setTimeout(() => { hovered.value = null }, 50)
}

const definitions = computed(() => {
    const item = hovered.value?.item
    if (!item) return
    const dict = thesaurus.value
    const word = [lookupWord(item), item.surface].find(key => Object.hasOwn(dict, key))
    if (!word) return
    const rows = []
    for (const [reading, meaning] of dict[word]) {
        const row = { reading: reading || word, meaning }
        if (reading === item.reading) {
            if (dict[word].length === 1) row.reading = ''
            rows.unshift(row)
        } else rows.push(row)
    }
    return rows
})

watchPostEffect(() => {
    const tip = tooltip.value
    if (!hovered.value || !definitions.value || !tip) return
    const { left, top, bottom } = hovered.value.el.getBoundingClientRect()
    const requiredHeight = tip.offsetHeight + 8
    const below = innerHeight - bottom >= requiredHeight || top < requiredHeight
    const y = below ? bottom + 4 : top - tip.offsetHeight - 4
    tip.style.setProperty('--gap-top', below ? '-4px' : '100%')
    tip.style.left = Math.max(4, Math.min(left, innerWidth - tip.offsetWidth - 4)) + 'px'
    tip.style.top = Math.max(4, y) + 'px'
})
const translationText = ref("")
const translateKatakana = ref(false)

const katakana_cache = {}
const katakana_blacklist = ref(new Set())

let katakana_useAI = false;

onMounted(async () => {
    console.log('mounted');
    window.chrome.webview.addEventListener('message', handleMessage)

    postMessage("INIT")
    try {
        const response = await fetch('/jitendex-thesaurus.json')
        thesaurus.value = await response.json()
    } catch (error) {
        console.warn('词库加载失败', error)
    }
});

onUnmounted(() => {
    // 避免热重载后重复注册事件
    window.chrome.webview.removeEventListener('message', handleMessage)
})

function handleMessage(event) {
    const { type, payload } = event.data
    console.log(type, payload)
    switch (type) {
        case 'katakana.updateWord':
            setKatakana(...payload);
            break;
        case 'katakana.setUseAI':
            katakana_useAI = payload;
            break;
        case 'updateData':
            updateData(payload)
            break;
        case 'clearTranslationText':
            clearTranslationText()
            break;
        case 'appendTranslationText':
            appendTranslationText(payload)
            break;
        case 'runGoogleTrans':
            runGoogleTrans(payload)
            break;
        case 'runGoogleTransV2':
            runGoogleTransV2(payload)
            break;
        case 'setTranslateKatakana':
            setTranslateKatakana(payload)
    }
}

function lookupWord({ basic, surface }) {
    return basic && basic !== '*' ? basic : surface
}

function setTranslateKatakana(value) {
    translateKatakana.value = value
    if (value === true) {
        katakanaToEnglish()
    }
}

function setKatakanaBlacklist(item) {
    if (!onlyHasKatakana(item.surface)) {
        return
    }
    if (katakana_blacklist.value.has(item.surface)) {
        delete katakana_cache[item.surface]
        katakana_blacklist.value.delete(item.surface)
        item.english = ''
        if (translateKatakana.value === true) {
            itemKatakanaToEnglish(item)
        }
    } else {
        katakana_blacklist.value.add(item.surface)
    }
}

function shouldShowEnglish(item) {
    return item.english !== '' && translateKatakana.value === true && !katakana_blacklist.value.has(item.surface);
}

function itemRuby(item) {
    if (shouldShowEnglish(item)) return item.english
    return item.reading === '' ? 'ㅤ' : item.reading
}

function itemKatakanaToEnglish(item) {
    var surface = item.surface
    if (onlyHasKatakana(surface) && item.english === '') {
        if (katakana_blacklist.value.has(surface)) {
            console.log("blacklist")
        } else if (katakana_cache[surface] !== undefined) {
            console.log("???")
            item.english = katakana_cache[surface]
        } else {
            if (katakana_useAI) {
                postMessage("[KATAKANA_GPT]" + surface)
            } else {
                googleTransV2(surface, res => {
                    item.english = res
                    katakana_cache[surface] = res
                })
            }
        }
    }
}

function setKatakana(word, english) {
    data.value.forEach(item => {
        if (item.surface === word) {
            item.english = english
            katakana_cache[word] = english
        }
    })
}

function onlyHasKatakana(text) {
    return Kuroshiro.Util.hasKatakana(text) && !Kuroshiro.Util.hasHiragana(text) && !Kuroshiro.Util.hasKanji(text) && text !== "ー"
}

function katakanaToEnglish() {
    data.value.forEach(element => {
        itemKatakanaToEnglish(element)
    })
}
async function updateData(newData) {
    hovered.value = null
    clearTranslationText()
    data.value = newData
    
    // 遍历数组，将每个元素的reading属性转换为平假名
    data.value.forEach(element => {        
        element.reading ??= '';
        element.basic ??= '';
        element.pos ??= '';
        element.reading = Kuroshiro.Util.kanaToHiragna(element.reading)
        if (element.reading == element.surface) {
            element.reading = ''
        }
        element.english = ''
    });
    if (translateKatakana.value === true) {
        katakanaToEnglish()
    }
}

function clearTranslationText() {
    translationText.value = ""
}

function appendTranslationText(text) {
    translationText.value += text
}

function postMessage(message) {
    window.chrome.webview.postMessage(message)
    // console.log('postMessage', message)
}

function runGoogleTrans(text) {
    console.log("runGoogleTrans")
    googleTranslation(text, res => {
        translationText.value = res
    }, "zh-CN")
}

function runGoogleTransV2(text) {
    console.log("runGoogleTransV2")
    googleTransV2(text, res => {
        translationText.value = res
    }, "zh-CN")
}

onUnmounted(() => {
    cancelHide()
    console.log('unmounted');
    delete window.updateData
});


</script>

<style scoped>
#root {
    flex: 1;
    text-align: left;
    /* display: flex;
    justify-content: center;
    text-align: center;
    align-items: center; */
    padding: 5px;
}

.tooltip {
    position: fixed;
    z-index: 1;
    width: max-content;
    max-width: min(28rem, 100vw - 24px);
    overflow-wrap: anywhere;
    padding: 4px 8px;
    border-radius: 4px;
    background: white;
    color: black;
}

/* 让单词和提示框之间的间隙也能接收鼠标事件 */
.tooltip::before {
    content: '';
    position: absolute;
    inset: var(--gap-top) 0 auto;
    height: 4px;
}

.reading {
    color: #245ac2;
}

#div-translate {
    font-size: 1.5em;
    font-weight: 600;
    text-align: left;
    word-break: break-all;
    word-wrap: break-word;
    white-space: pre-wrap;
    line-height: 2;
}

ruby {
    font-size: 2em;
    padding: 0;
    /* margin: 2px; */
    display: inline-flex;
    flex-direction: column-reverse;
    /* line-height: 1; */
    text-align: center;
    justify-content: center;
}

ruby a {
    text-decoration: none;
    font-weight: 600;
    line-height: 1;
}

rb,
rt {
    display: inline;
    line-height: 1.5;

    text-align: center;
    font-weight: 600;
    font-size: 00.7em;
}

.particle {
    color: #ff9900;
}

a:hover {
    color: #535bf2;
}

.noun {
    /* border-bottom: solid rgba(255, 255, 255, 0.5); */
    background-color: rgba(255, 255, 255, 0.18);
}

.in-blacklist {
    color: #AAAAAA;
}

.english {
    color: #4de4ff;
}

.unselectable {
    -webkit-touch-callout: none;
    -webkit-user-select: none;
    -khtml-user-select: none;
    -moz-user-select: none;
    -ms-user-select: none;
    user-select: none;
}

@media (prefers-color-scheme: light) {
    .reading {
        color: #fcff46;
    }

    .tooltip {
        background: rgba(0, 0, 0, 1);
        color: white;
    }

    .english {
        color: #535bf2;
    }

    .particle {
        color: #ff9900;
    }

    .noun {
        /* border-bottom: solid rgba(0, 195, 255, 1); */
        background-color: rgba(0, 195, 255, 0.3);
    }
}
</style>
