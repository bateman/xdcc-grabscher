// Based on Sonarr's Utilities/String/translate.ts (GPL-3.0-or-later),
// modified for XDCCGetarr on 2026-12-19: English only, no download of translations.
import strings from './en';

export function translate(
  key: string,
  tokens: Record<string, string | number | boolean> = {}
) {
  const translation = strings[key] ?? key;

  tokens.appName = 'XDCCGetarr';

  return translation.replace(/\{([a-z0-9]+?)\}/gi, (match, tokenMatch) =>
    String(tokens[tokenMatch] ?? match)
  );
}

export default translate;
