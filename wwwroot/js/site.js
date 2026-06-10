// Global Women Safety Helper functions

// Mock Geolocation tracker simulation
function simulateGPSTracking(userId, onUpdateCallback) {
    if (!navigator.geolocation) {
        console.warn("Geolocation not supported by browser. Simulating mock movement.");
    }
    
    // Central New Delhi coordinates for mock route progression
    let startLat = 28.5921;
    let startLng = 77.0460;
    
    let endLat = 28.6139;
    let endLng = 77.2090;
    
    let steps = 0;
    const maxSteps = 20;
    
    const interval = setInterval(() => {
        steps++;
        const pct = steps / maxSteps;
        const currentLat = startLat + (endLat - startLat) * pct;
        const currentLng = startLng + (endLng - startLng) * pct;
        const speed = 12 + Math.random() * 8; // km/h
        
        // Post update to database api
        fetch('/User/UpdateLocationAPI', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
            },
            body: `userId=${userId}&latitude=${currentLat}&longitude=${currentLng}&speed=${speed}`
        })
        .then(response => response.json())
        .then(data => {
            console.log("Telemetry location log updated:", data);
            
            // Format estimates
            const distRemaining = (10.5 * (1 - pct)).toFixed(2) + " km";
            const etaMinutes = Math.round(30 * (1 - pct));
            const eta = etaMinutes > 0 ? etaMinutes + " mins" : "Arrived";
            
            if (onUpdateCallback) {
                onUpdateCallback(currentLat, currentLng, speed, distRemaining, eta);
            }
        })
        .catch(err => console.error("Telemetry update error:", err));

        if (steps >= maxSteps) {
            clearInterval(interval);
        }
    }, 4000);

    return interval;
}

// Siren Alarm simulator using Web Audio API
let audioContextInstance = null;
let sirenInterval = null;

function playSiren() {
    try {
        if (!audioContextInstance) {
            audioContextInstance = new (window.AudioContext || window.webkitAudioContext)();
        }
        
        if (sirenInterval) return; // already playing
        
        const playTone = () => {
            const osc = audioContextInstance.createOscillator();
            const gain = audioContextInstance.createGain();
            
            osc.connect(gain);
            gain.connect(audioContextInstance.destination);
            
            osc.type = 'sine';
            osc.frequency.setValueAtTime(800, audioContextInstance.currentTime);
            osc.frequency.linearRampToValueAtTime(1200, audioContextInstance.currentTime + 0.5);
            osc.frequency.linearRampToValueAtTime(800, audioContextInstance.currentTime + 1.0);
            
            gain.gain.setValueAtTime(0.3, audioContextInstance.currentTime);
            gain.gain.exponentialRampToValueAtTime(0.01, audioContextInstance.currentTime + 0.99);
            
            osc.start();
            osc.stop(audioContextInstance.currentTime + 1.0);
        };
        
        playTone();
        sirenInterval = setInterval(playTone, 1000);
    } catch (e) {
        console.error("Audio Context not allowed or supported yet:", e);
    }
}

function stopSiren() {
    if (sirenInterval) {
        clearInterval(sirenInterval);
        sirenInterval = null;
    }
}
