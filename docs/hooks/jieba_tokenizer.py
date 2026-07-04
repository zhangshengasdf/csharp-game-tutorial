import jieba

def jieba_tokenize(text):
    return list(jieba.cut_for_search(text))
