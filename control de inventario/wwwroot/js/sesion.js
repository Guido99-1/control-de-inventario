window.agoyanSesion = {
    set: function (nombre, valor) {
        document.cookie = nombre + "=" + encodeURIComponent(valor) + "; path=/; max-age=" + (60 * 60 * 24 * 30) + "; samesite=lax";
    },
    clear: function (nombre) {
        document.cookie = nombre + "=; path=/; max-age=0";
    }
};
