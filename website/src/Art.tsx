export function Windows() {
  return (
    <svg
      aria-hidden="true"
      viewBox="0 0 20 20"
      width="18"
      height="18"
      fill="currentColor"
    >
      <path d="M1 1h8.3v8.3H1zM10.7 1H19v8.3h-8.3zM1 10.7h8.3V19H1zm9.7 0H19V19h-8.3z" />
    </svg>
  );
}
export function Git() {
  return (
    <svg
      aria-hidden="true"
      viewBox="0 0 24 24"
      width="20"
      height="20"
      fill="currentColor"
    >
      <path d="M12 .7a11.7 11.7 0 0 0-3.7 22.8c.58.1.8-.25.8-.56v-2.2c-3.26.71-3.95-1.37-3.95-1.37-.54-1.35-1.31-1.71-1.31-1.71-1.06-.73.08-.72.08-.72 1.18.09 1.8 1.21 1.8 1.21 1.04 1.79 2.74 1.28 3.41.98.11-.76.41-1.28.75-1.57-2.6-.3-5.34-1.31-5.34-5.79 0-1.28.46-2.33 1.21-3.15-.12-.3-.52-1.49.11-3.1 0 0 .99-.32 3.22 1.2a11.3 11.3 0 0 1 5.87 0c2.23-1.52 3.21-1.2 3.21-1.2.64 1.61.24 2.8.12 3.1a4.54 4.54 0 0 1 1.2 3.15c0 4.5-2.74 5.49-5.35 5.78.42.37.8 1.08.8 2.18v3.21c0 .31.21.67.81.56A11.7 11.7 0 0 0 12 .7Z" />
    </svg>
  );
}
export function Signal() {
  return (
    <svg
      className="signal"
      aria-hidden="true"
      viewBox="0 0 1500 680"
      preserveAspectRatio="none"
    >
      <defs>
        <linearGradient id="fire">
          <stop stopColor="#ff5d00" />
          <stop offset=".13" stopColor="#ff8024" />
          <stop offset=".34" stopColor="#ff5400" stopOpacity="0" />
          <stop offset=".66" stopColor="#ff4800" stopOpacity="0" />
          <stop offset=".87" stopColor="#ff7312" />
          <stop offset="1" stopColor="#ff5000" />
        </linearGradient>
        <filter id="bloom" x="-25%" y="-70%" width="150%" height="240%">
          <feGaussianBlur stdDeviation="13" />
        </filter>
        <g id="ribbons" stroke="url(#fire)" fill="none">
          {Array.from({ length: 65 }, (_, i) => {
            const t = i / 64;
            return (
              <path
                key={i}
                opacity={0.16 + 0.72 * Math.pow(Math.cos(t * 5), 4)}
                strokeWidth={i % 7 === 0 ? 1.6 : 0.88}
                d={`M-50 ${182 + 305 * t} C 129 ${135 + 270 * t} 152 ${530 - 235 * t} 318 ${424 - 32 * t} S 566 300 764 413 S 1010 515 1140 ${420 - 106 * t} C 1310 ${344 - 182 * t} 1350 ${100 + 417 * t} 1560 ${235 + 150 * t}`}
              />
            );
          })}
        </g>
      </defs>
      <use href="#ribbons" filter="url(#bloom)" opacity=".85" />
      <use href="#ribbons" />
      <g className="sparks">
        {Array.from({ length: 165 }, (_, n) => (
          <circle
            key={n}
            cx={n % 2 ? (n * 83) % 495 : 1500 - ((n * 131) % 472)}
            cy={65 + ((n * n * 7) % 505)}
            r={n % 6 === 0 ? 1.6 : 0.85}
            fill="#ff7a18"
            opacity={0.15 + (n % 7) * 0.075}
          />
        ))}
      </g>
    </svg>
  );
}
export function Eater() {
  return (
    <svg viewBox="0 0 480 330" className="eater" aria-hidden="true">
      <defs>
        <linearGradient id="shell" x2=".2" y2="1">
          <stop stopColor="#ffbd69" />
          <stop offset=".38" stopColor="#ff780b" />
          <stop offset="1" stopColor="#ca3600" />
        </linearGradient>
      </defs>
      <g transform="rotate(-8 300 165)">
        <rect x="158" y="53" width="278" height="232" rx="54" fill="#9e3100" />
        <rect
          x="140"
          y="40"
          width="278"
          height="232"
          rx="54"
          fill="url(#shell)"
          stroke="#ff9a41"
          strokeWidth="3"
        />
        <rect x="159" y="59" width="240" height="185" rx="38" fill="#140b08" />
        <g className="eyes" fill="#fff4d9">
          <rect x="219" y="91" width="24" height="48" rx="12" />
          <rect x="309" y="91" width="24" height="48" rx="12" />
        </g>
        <path
          fill="#ff7300"
          d="M191 159Q278 181 366 159Q341 224 278 224Q215 224 191 159"
        />
        <path fill="#140b08" d="M203 168Q280 187 352 168Q275 266 203 168" />
        <path fill="white" d="M203 168l35 6-15 20zm149 0-37 6 16 20z" />
        <path d="M251 207q27-25 53 0-25 18-53 0" fill="#ff6943" />
        <g className="snack">
          <rect x="12" y="85" width="93" height="80" rx="10" fill="#fafafa" />
          <circle cx="38" cy="108" r="10" fill="#ff7000" />
          <path d="M21 154l24-25 11 10 18-25 22 40" fill="#251912" />
        </g>
        <circle cx="349" cy="258" r="4" />
        <rect x="360" y="254" width="19" height="8" rx="4" />
      </g>
    </svg>
  );
}
