mergeInto(LibraryManager.library, {

  ShowAdv : function() {
    ysdk.adv.showFullscreenAdv({
      callbacks: {
        onOpen: function() {
          SendMessage('Player', 'PauseOnAds');
        },
        onClose: function(wasShown) {
          SendMessage('Player', 'ContinueOnAds');
          // some action after close
        },
        onError: function(error) {
          // some action on error
        }
      }
    })
  },

  SkipLV : function() {
    ysdk.adv.showRewardedVideo({
      callbacks: {
        onOpen: function()  {
          SendMessage('Player', 'PauseOnAds');
        },
        onRewarded: function()  {
          console.log('Rewarded!');
          SendMessage('Portal', 'UnLockLevel')
        },
        onClose: function()  {
          SendMessage('LevelManager', 'OnFadeComplete');
          SendMessage('Player', 'ContinueOnAds');
        }, 
        onError: function(error)  {
          console.log('Error while open video ad:', error);
        }
      }
    })
  },

  GivingHearts : function() {
    ysdk.adv.showRewardedVideo({
      callbacks: {
        onOpen: function()  {
          SendMessage('Player', 'PauseOnAds');
        },
        onRewarded: function()  {
          console.log('Rewarded!');
        },
        onClose: function()  {
          SendMessage('Player', 'ContinueOnAds');
          SendMessage('Player', 'GiveHearts');
        }, 
        onError: function(error)  {
          console.log('Error while open video ad:', error);
        }
      }
    })
  },

  Recovering : function() {
    ysdk.adv.showRewardedVideo({
      callbacks: {
        onOpen: function()  {
          console.log('Start');
          SendMessage('Player', 'AudioShutdown');
        },
        onRewarded: function()  {
          console.log('Rewarded!');
        },
        onClose: function()  {
          SendMessage('Player', 'RewardIsRecovering');
          SendMessage('Player', 'ContinueOnAds');
        }, 
        onError: function(error)  {
          console.log('Error while open video ad:', error);
        }
      }
    })
  },
});