import { useState } from "react";
import { Activity, Bell, Home, Flame, Trophy, MessageCircle, Sparkles, Users, Send, ShieldCheck, Zap, Radio, ChevronRight, Crown } from "lucide-react";

const menu = [
  ["overview", "Live match", Home],
  ["predictions", "Predictions", Flame],
  ["leaderboard", "Leaderboard", Trophy],
  ["chat", "Fan zone", MessageCircle],
  ["ask", "Ask the match", Sparkles],
];

const deliveries = [
  ["52.3", "FOUR", "Kohli finds the gap through extra cover", "+4", "four"],
  ["52.2", "1 RUN", "Worked gently into the leg side", "+1", ""],
  ["52.1", "DOT", "Good length, defended back to the bowler", "0", ""],
  ["51.6", "SIX", "Smashed over long-on. Into the crowd!", "+6", "six"],
  ["51.5", "WICKET", "Edge carries safely to the keeper", "W", "wicket"],
];

function Heading({ eyebrow, title, description }) {
  return <div className="page-heading"><div className="eyebrow">{eyebrow}</div><h1>{title}</h1><p>{description}</p></div>;
}
function Panel({ children, className = "" }) {
  return <section className={`panel ${className}`}>{children}</section>;
}
function App() {
  const [page, setPage] = useState("overview");
  const [bucket, setBucket] = useState("6-10");
  const [saved, setSaved] = useState(false);
  const [mobileOpen, setMobileOpen] = useState(false);
  const [messages, setMessages] = useState([
    { name: "Rohan", text: "That was a beautiful cover drive!", mine: false },
    { name: "Aditi", text: "Need a wicket here. Come on Australia!", mine: false },
    { name: "Vaishu", text: "What a contest this is 🔥", mine: true },
  ]);
  const [message, setMessage] = useState("");
  const [question, setQuestion] = useState("");
  const [answer, setAnswer] = useState("");

  function sendMessage(e) {
    e.preventDefault();
    if (!message.trim()) return;
    setMessages([...messages, { name: "Vaishu", text: message.trim(), mine: true }]);
    setMessage("");
  }
  function askMatch(e) {
    e.preventDefault();
    if (!question.trim()) return;
    const q = question.toLowerCase();
    if (q.includes("score") || q.includes("run")) setAnswer("India are 184/4 after 52.3 overs in this demo match. Virat Kohli is at the crease.");
    else if (q.includes("wicket")) setAnswer("India have lost 4 wickets in this demo match. See the ball-by-ball feed for recent events.");
    else setAnswer("This is a frontend preview using sample data. After integration, this answer will come from your ASP.NET Core Ask Match API.");
  }

  const current = menu.find(x => x[0] === page)?.[1] || "Profile";
  return <div className="app-shell">
    <aside className={`sidebar ${mobileOpen ? "open" : ""}`}>
      <div className="brand"><div className="brand-icon"><Activity/></div><div><b>krikbuzz<span>live</span></b><small>THE FAN EXPERIENCE</small></div></div>
      <div className="menu-label">MENU</div>
      <nav>{menu.map(([id, label, Icon]) => <button key={id} className={`nav-link ${page === id ? "active" : ""}`} onClick={() => {setPage(id);setMobileOpen(false);}}><Icon size={18}/><span>{label}</span>{id === "overview" && <i className="online-dot"/>}</button>)}</nav>
      <div className="sidebar-bottom"><div className="fan-card"><Crown size={18}/><b>Made for fans</b><p>Follow every ball. Feel every moment.</p></div><div className="user-row"><div className="avatar">V</div><div><b>Vaishu</b><small>Cricket fan</small></div></div></div>
    </aside>

    <main className="main">
      <header className="topbar"><button className="mobile-toggle" onClick={() => setMobileOpen(!mobileOpen)}><Users size={19}/></button><div className="breadcrumb">MATCH CENTRE <span>/</span> <b>{current.toUpperCase()}</b></div><div className="top-actions"><span className="demo-live"><i/> LIVE DEMO</span><Bell size={18}/><div className="top-avatar">V</div></div></header>
      <div className="content">
        {page === "overview" && <Overview go={setPage}/>}
        {page === "predictions" && <Predictions bucket={bucket} setBucket={setBucket} saved={saved} save={() => setSaved(true)}/>}
        {page === "leaderboard" && <Leaderboard/>}
        {page === "chat" && <Chat messages={messages} message={message} setMessage={setMessage} send={sendMessage}/>}
        {page === "ask" && <Ask question={question} setQuestion={setQuestion} answer={answer} ask={askMatch}/>}
      </div>
      <footer><span>© 2026 Krikbuzz Live</span><span>Built for the love of cricket <b>♥</b></span><span className="demo-note">DEMO DATA · NOT LIVE MATCH DATA</span></footer>
    </main>
  </div>;
}
function Overview({ go }) {
  return <>
    <Heading eyebrow="SUNDAY · TEST MATCH" title="Match centre" description="Every ball, every moment. Stay in the game."/>
    <section className="score-hero">
      <div className="hero-top"><span>🏆 BORDER–GAVASKAR TROPHY · 2ND TEST</span><b className="live-pill"><i/> LIVE</b></div>
      <div className="teams">
        <div className="team"><div className="flag india">IND</div><b>India</b><small>HOME</small></div>
        <div className="score-centre"><div className="score-line"><strong>184<span>/4</span></strong><em>VS</em><strong>176<span>/10</span></strong></div><div className="overs">52.3 OVERS <i>•</i> 1ST INNINGS</div><p>India lead by 8 runs in this demo</p></div>
        <div className="team"><div className="flag australia">AUS</div><b>Australia</b><small>AWAY</small></div>
      </div>
      <div className="hero-footer"><span><i/> Match in progress</span><span>Day 3 · Session 2</span><span>Sample match data</span></div>
    </section>
    <div className="stats-grid">
      <Stat label="RUN RATE" value="3.50" note="Current run rate" Icon={Activity}/>
      <Stat label="PARTNERSHIP" value="42" note="Runs · 68 balls" Icon={Users}/>
      <Stat label="REQUIRED" value="—" note="Test match format" Icon={Zap}/>
      <Stat label="LAST 5 OVERS" value="21/1" note="4.20 runs per over" Icon={Radio}/>
    </div>
    <div className="dashboard-grid">
      <Panel><div className="panel-heading"><div><div className="eyebrow">THE ACTION</div><h2>Ball-by-ball</h2></div><span className="muted">RECENT</span></div>
        <div className="over-summary"><span>OVER 52</span><div className="chips"><b>•</b><b className="four-chip">4</b><b>1</b><b>•</b><b>2</b><b>1</b></div><strong>8 RUNS</strong></div>
        {deliveries.map((d,i)=><div className="delivery" key={i}><span>{d[0]}</span><b className={d[4]}>{d[1]}</b><p>{d[2]}</p><strong>{d[3]}</strong></div>)}
        <div className="panel-foot">Recent deliveries · sample data</div>
      </Panel>
      <div className="right-stack">
        <Panel><div className="panel-heading"><div className="eyebrow">AT THE CREASE<h2>Batters</h2></div><span className="green-label">● LIVE</span></div><Player name="Virat Kohli" runs="68" balls="112"/><Player name="KL Rahul" runs="31" balls="54"/><hr/><div className="bowler"><span>Bowler</span><b>Pat Cummins</b><strong>2/48 <small>(14.3)</small></strong></div></Panel>
        <div className="prediction-callout"><div className="callout-icon"><Flame/></div><div><small>MAKE YOUR CALL</small><b>Predict the next over</b><span>Pick a runs range and earn points</span></div><button onClick={() => go("predictions")}>Play <ChevronRight size={15}/></button></div>
        <Panel><div className="panel-heading"><div className="eyebrow">FAN ZONE<h2>Top fans</h2></div><button className="text-button" onClick={() => go("leaderboard")}>View all →</button></div>{[["01","Rohan","120"],["02","Aditi","95"],["03","Vaishu","80"]].map(x=><div className="mini-leader" key={x[0]}><span>{x[0]}</span><div className="mini-avatar">{x[1][0]}</div><b>{x[1]}</b><strong>{x[2]} pts</strong></div>)}</Panel>
      </div>
    </div>
  </>;
}
function Stat({label,value,note,Icon}) { return <div className="stat-card"><Icon/><span>{label}</span><b>{value}</b><small>{note}</small></div>; }
function Player({name,runs,balls}) { return <div className="player"><div className="player-avatar">{name.split(" ").map(x=>x[0]).join("")}</div><div className="player-name"><b>{name}</b><small>RIGHT HAND BAT</small></div><strong>{runs}<small> ({balls})</small></strong></div>; }

function Predictions({bucket,setBucket,saved,save}) {
  return <><Heading eyebrow="FAN CHALLENGE" title="Over predictions" description="Trust your cricket instincts. Predict the runs in the next over."/>
    <div className="feature-grid"><Panel><div className="panel-heading"><div className="eyebrow">NEXT UP<h2>Over 53 · India batting</h2></div><span className="live-pill">OPEN</span></div><div className="match-strip"><div className="flag india small-flag">IND</div><div><b>India vs Australia</b><small>Choose the total runs scored in this over</small></div></div>
      <div className="bucket-options">{["0-5","6-10","11+"].map(x=><button key={x} className={`bucket ${bucket===x?"chosen":""}`} onClick={()=>setBucket(x)}><b>{x}</b><small>{x==="0-5"?"Quiet over":x==="6-10"?"Steady scoring":"Big over"}</small>{bucket===x&&<i>✓</i>}</button>)}</div>
      {saved?<div className="success"><ShieldCheck/> Prediction saved: <b>{bucket} runs</b> (demo only).</div>:<button className="primary-button wide" onClick={save}>Submit prediction <ChevronRight size={16}/></button>}<p className="fine-print">Demo interaction only. Not yet connected to your backend.</p></Panel>
      <Panel><div className="eyebrow">HOW SCORING WORKS</div><h2>Play smart. Earn points.</h2><Points value="+10" title="Exact prediction" note="Match the correct runs range"/><Points value="+3" title="Close prediction" note="Choose an adjacent runs range"/><Points value="0" title="Not quite" note="Any other prediction"/><div className="your-points">Your current points <b>80 <small>PTS</small></b></div></Panel></div>
    <Panel className="lower-panel"><div className="eyebrow">YOUR ACTIVITY</div><h2>Recent predictions</h2><div className="empty-state"><Flame/><b>Your prediction history will appear here</b><span>Make a prediction above to get started.</span></div></Panel>
  </>;
}
function Points({value,title,note}) { return <div className="points-row"><b>{value}</b><div><strong>{title}</strong><small>{note}</small></div></div>; }

function Leaderboard() {
  const people=[["01","Rohan Mehta","120","4 correct"],["02","Aditi Sharma","95","3 correct"],["03","Vaishu","80","2 correct"],["04","Arjun Patel","65","1 correct"],["05","Neha Joshi","50","1 correct"]];
  return <><Heading eyebrow="THE FAN RACE" title="Leaderboard" description="The fans who know the game. Climb the rankings with every prediction."/><div className="podium">{[people[1],people[0],people[2]].map((p,i)=><div className={`podium-card p${i}`} key={p[0]}><Crown/><div className="podium-avatar">{p[1][0]}</div><b>{p[1]}</b><strong>{p[2]} <small>PTS</small></strong><span>RANK #{p[0]}</span></div>)}</div><Panel className="table-panel"><div className="eyebrow">THIS MATCH<h2>Fan rankings</h2></div>{people.map(p=><div className="leader-row" key={p[0]}><span>{p[0]}</span><div className="mini-avatar">{p[1][0]}</div><div className="leader-name"><b>{p[1]} {p[1]==="Vaishu"&&<em>YOU</em>}</b><small>{p[3]}</small></div><strong>{p[2]} <small>PTS</small></strong></div>)}</Panel></>;
}
function Chat({messages,message,setMessage,send}) {
  return <><Heading eyebrow="COMMUNITY" title="Fan zone" description="Share reactions, celebrate big moments and enjoy the match together."/><Panel className="chat-panel"><div className="chat-heading"><div className="chat-icon"><Users/></div><div><b>India vs Australia · Match chat</b><small>● Fans are chatting</small></div><span>128 online</span></div><div className="chat-notice"><ShieldCheck size={16}/> Keep it friendly. Messages in this preview stay in your browser.</div><div className="messages">{messages.map((m,i)=><div className={`message ${m.mine?"mine":""}`} key={i}><div className="message-avatar">{m.name[0]}</div><div><b>{m.name}</b><p>{m.text}</p></div></div>)}</div><form className="compose" onSubmit={send}><input value={message} onChange={e=>setMessage(e.target.value)} placeholder="Share your thoughts..." maxLength={240}/><button aria-label="Send message"><Send size={17}/></button></form><p className="fine-print">Be respectful. Abuse and spam are not allowed.</p></Panel></>;
}
function Ask({question,setQuestion,answer,ask}) {
  return <><Heading eyebrow="YOUR CRICKET COMPANION" title="Ask the match" description="Curious about the game? Ask a question and get match insights."/><div className="ask-banner"><Sparkles size={30}/><div><small>AI MATCH ASSISTANT</small><h2>Let's talk cricket.</h2><p>Ask about the score, recent overs, players or match situation.</p></div></div><Panel className="ask-panel"><form onSubmit={ask}><label>YOUR QUESTION</label><div className="ask-input"><input value={question} onChange={e=>setQuestion(e.target.value)} placeholder="e.g. What is India's current score?"/><button className="primary-button">Ask <ChevronRight size={15}/></button></div></form><div className="suggestions"><span>TRY ASKING</span>{["What is the current score?","How many wickets have fallen?","Who is batting now?"].map(q=><button key={q} onClick={()=>setQuestion(q)}>{q}</button>)}</div>{answer&&<div className="answer"><b><Sparkles size={16}/> MATCH INSIGHT · DEMO ANSWER</b><p>{answer}</p></div>}</Panel><p className="fine-print">This preview uses sample data. It will connect to your Ask Match API later.</p></>;
}
export default App;
